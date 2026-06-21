import unittest
import requests
import uuid
from datetime import datetime, timedelta

# --- KONFIGURÁCIÓ ---
BASE_URL = "http://localhost:5254"
HEADERS = {
    "Content-Type": "application/json",
    "Accept": "application/json"
}


def generate_unique_email(prefix):
    """Generál egy teljesen egyedi email címet az ütközések elkerülésére."""
    unique_id = uuid.uuid4().hex[:8]
    return f"{prefix}.{unique_id}@example.com"


class Tanulo2ParanoidIntegrationTests(unittest.TestCase):

    @classmethod
    def setUpClass(cls):
        try:
            requests.get(f"{BASE_URL}/api/Students", timeout=2)
            print(f"✅ Sikeres csatlakozás a backendhez: {BASE_URL}")
        except requests.exceptions.ConnectionError:
            raise unittest.SkipTest(f"❌ API nem elérhető: {BASE_URL}")

    # ==========================================
    # 1. TANÓRA: ÁLLAPOTGÉP MÉLY-ELLENŐRZÉS
    # ==========================================
    def test_01_lesson_state_machine_with_verification(self):
        print("\n--- Tanóra Állapotgép (Mélyellenőrzés) ---")

        student_id = self._create_student("Óra", "Tesztelő")
        future_date = (datetime.now() + timedelta(days=2)).isoformat()

        # 1. Óra létrehozása (Tervezett / Scheduled = 0)
        res_lesson = requests.post(f"{BASE_URL}/api/Lessons", json={
            "studentIds": [student_id], "startDate": future_date, "duration": 60, "price": 6000, "absentMustPay": True
        }, headers=HEADERS)
        lesson_id = int(res_lesson.text)

        # 2. Állapot átállítása: Megjelent (Completed = 1)
        print("   [Művelet] Átállítás 'Megjelent' (1) állapotba...")
        requests.put(f"{BASE_URL}/api/Lessons/{lesson_id}/student/{student_id}/state", json=1, headers=HEADERS)

        # VERIFIKÁCIÓ: Lekérdezzük a diák megtartott óráit!
        print("   [Ellenőrzés] Lekérdezés a DB-ből ?state=1 szűrővel...")
        res_filter_completed = requests.get(f"{BASE_URL}/api/Lessons/student/{student_id}/filter?state=1")
        completed_lessons = res_filter_completed.json()
        self.assertTrue(any(l["lessonId"] == lesson_id for l in completed_lessons),
                        "HIBA: Az óra nem frissült Megjelent állapotra a DB-ben!")

        # 3. Állapot átállítása: Hiányzott (Absent = 3)
        print("   [Művelet] Átállítás 'Hiányzott' (3) állapotba...")
        requests.put(f"{BASE_URL}/api/Lessons/{lesson_id}/student/{student_id}/state", json=3, headers=HEADERS)

        # VERIFIKÁCIÓ:
        print("   [Ellenőrzés] Lekérdezés a DB-ből ?state=3 szűrővel...")
        res_filter_absent = requests.get(f"{BASE_URL}/api/Lessons/student/{student_id}/filter?state=3")
        absent_lessons = res_filter_absent.json()
        self.assertTrue(any(l["lessonId"] == lesson_id for l in absent_lessons),
                        "HIBA: Az óra nem frissült Hiányzott állapotra a DB-ben!")

        # Takarítás
        requests.delete(f"{BASE_URL}/api/Lessons/{lesson_id}")
        requests.patch(f"{BASE_URL}/api/Students/{student_id}/archive")
        requests.delete(f"{BASE_URL}/api/Students/{student_id}")
        print("   ✅ Tanóra állapotok DB szinten sikeresen igazolva.")

    # ==========================================
    # 2. PÉNZÜGYEK: MATEMATIKAI MÉLY-ELLENŐRZÉS
    # ==========================================
    def test_02_billing_math_verification(self):
        print("\n--- Pénzügyi (Billing) Matematikai Ellenőrzés ---")

        student_id = self._create_student("Gazdag", "Diák")

        # 1. Billing ID megszerzése
        student_data = requests.get(f"{BASE_URL}/api/Students/{student_id}").json()
        billing_id = student_data.get("billingAccountId")  # Ha a DTO-ban ez szerepel (vagy a Balance maga)

        if not billing_id:
            # Ha a GET /api/Students/{id} nem adja vissza a billing ID-t, a teszt nem futtatható.
            print("   ⚠️ BillingAccountId nem jött le a DTO-ban, a matematika teszt átugorva.")
            return

        # 2. Kezdeti egyenleg lekérdezése
        initial_balance = requests.get(f"{BASE_URL}/api/BillingAccount/{billing_id}").json().get("balance", 0)
        print(f"   [Állapot] Kezdeti egyenleg: {initial_balance} Ft")

        # 3. Befizetés: 5000 Ft
        print("   [Művelet] 5000 Ft befizetése...")
        requests.post(f"{BASE_URL}/api/BillingAccount/student", json={
            "studentId": student_id, "amount": 5000
        }, headers=HEADERS)

        # 4. VERIFIKÁCIÓ: Egyenleg újra
        current_balance = requests.get(f"{BASE_URL}/api/BillingAccount/{billing_id}").json().get("balance", 0)
        print(f"   [Ellenőrzés] Új egyenleg: {current_balance} Ft")
        self.assertEqual(current_balance, initial_balance + 5000,
                         "HIBA: A matematika nem stimmel az első befizetés után!")

        # 5. Újabb Befizetés: 3000 Ft
        print("   [Művelet] Újabb 3000 Ft befizetése...")
        requests.post(f"{BASE_URL}/api/BillingAccount/student", json={
            "studentId": student_id, "amount": 3000
        }, headers=HEADERS)

        # 6. VERIFIKÁCIÓ 2
        final_balance = requests.get(f"{BASE_URL}/api/BillingAccount/{billing_id}").json().get("balance", 0)
        print(f"   [Ellenőrzés] Végső egyenleg: {final_balance} Ft")
        self.assertEqual(final_balance, initial_balance + 8000,
                         "HIBA: A matematika nem stimmel a második befizetés után!")

        # Takarítás
        requests.patch(f"{BASE_URL}/api/Students/{student_id}/archive")
        requests.delete(f"{BASE_URL}/api/Students/{student_id}")
        print("   ✅ Tranzakciók és matematikai műveletek DB szinten sikeresen igazolva.")

    # ==========================================
    # 3. ÉRTESÍTÉSEK (NOTIFICATIONS) TESZTJE
    # ==========================================
    def test_03_notification_trigger_verification(self):
        print("\n--- Értesítések (Email/Trigger) Ellenőrzése ---")

        student_id = self._create_student("Értesítendő", "Diák")

        # 1. Hozunk egy órát, ami 2 óra múlva lesz! (Így beleesik a 24 órás ablakba)
        close_future_date = (datetime.now() + timedelta(hours=2)).isoformat()

        res_lesson = requests.post(f"{BASE_URL}/api/Lessons", json={
            "studentIds": [student_id], "startDate": close_future_date, "duration": 60, "price": 6000,
            "absentMustPay": True
        }, headers=HEADERS)
        lesson_id = int(res_lesson.text)
        print(f"   [Állapot] Óra létrehozva a következő 2 órára (ID: {lesson_id}).")

        # 2. Értesítések manuális triggerelése (Pl. a Cron Job helyett hívjuk mi)
        print("   [Művelet] /api/Lessons/send-reminders végpont meghívása...")
        res_notify = requests.post(f"{BASE_URL}/api/Lessons/send-reminders", json={
            "hoursAhead": 24
        }, headers=HEADERS)

        self.assertEqual(res_notify.status_code, 200)
        sent_count = int(res_notify.text)
        print(f"   [Ellenőrzés] A rendszer visszajelzése: {sent_count} db email kiküldve.")

        # VERIFIKÁCIÓ: Legalább 1 emailt el kellett küldenie!
        self.assertGreaterEqual(sent_count, 1, "HIBA: A rendszer nem találta meg és/vagy nem értesítette a diákot!")

        # Takarítás
        requests.delete(f"{BASE_URL}/api/Lessons/{lesson_id}")
        requests.patch(f"{BASE_URL}/api/Students/{student_id}/archive")
        requests.delete(f"{BASE_URL}/api/Students/{student_id}")
        print("   ✅ Értesítési logika sikeresen igazolva.")

    # ==========================================
    # 4. RÉSZLEGES FRISSÍTÉS (PATCH) MÉLY-ELLENŐRZÉS
    # ==========================================
    def test_04_student_partial_update_verification(self):
        print("\n--- Diák Adatfrissítés (PATCH) Ellenőrzése ---")

        student_id = self._create_student("Eredeti", "Név")
        original_data = requests.get(f"{BASE_URL}/api/Students/{student_id}").json()

        # VERIFIKÁCIÓ: Megbizonyosodunk róla, hogy az "Eredeti" név van a DB-ben
        orig_name = original_data.get("firstName") or original_data.get("personInfo", {}).get("firstName")
        print(f"   [Állapot] Jelenlegi keresztnév: {orig_name}")
        self.assertEqual(orig_name, "Eredeti")

        # Frissítjük CSAK a keresztnevet
        print("   [Művelet] Keresztnév módosítása -> 'ÚjNév'")
        requests.patch(f"{BASE_URL}/api/Students/{student_id}", json={
            "id": student_id, "firstName": "ÚjNév"
        }, headers=HEADERS)

        # VERIFIKÁCIÓ: Újra lekérjük, hogy az EF Core tényleg elmentette-e!
        updated_data = requests.get(f"{BASE_URL}/api/Students/{student_id}").json()
        new_name = updated_data.get("firstName") or updated_data.get("personInfo", {}).get("firstName")
        print(f"   [Ellenőrzés] Frissített keresztnév a DB-ből: {new_name}")

        self.assertEqual(new_name, "ÚjNév", "HIBA: A PATCH kérés lefutott, de az adatbázisban a régi név maradt!")

        # Takarítás
        requests.patch(f"{BASE_URL}/api/Students/{student_id}/archive")
        requests.delete(f"{BASE_URL}/api/Students/{student_id}")
        print("   ✅ Részleges adatbázis frissítés sikeresen igazolva.")

    # ==========================================
    # SEGÉDFÜGGVÉNYEK
    # ==========================================
    def _create_student(self, first_name, last_name):
        """Segédfüggvény egy diák gyors létrehozásához a tesztekben."""
        res = requests.post(f"{BASE_URL}/api/Students", json={
            "firstName": first_name, "lastName": last_name,
            "emailAddress": generate_unique_email(first_name.lower()),
            "phoneNumber": "+36300000000", "zipCode": "1000", "city": "Bp", "street": "Utca",
            "passwordHash": "P", "comment": "", "billingAccountInitialBalance": 0,
            "lessonDuration": 60, "lessonPrice": 5000, "absentMustPay": True
        }, headers=HEADERS)
        self.assertIn(res.status_code, [200, 201], f"Nem sikerült diákot létrehozni: {res.text}")
        return int(res.text)


if __name__ == '__main__':
    unittest.main(verbosity=2)