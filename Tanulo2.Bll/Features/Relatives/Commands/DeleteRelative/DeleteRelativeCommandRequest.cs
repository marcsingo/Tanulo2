using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.Relatives.Commands.DeleteRelative
{
    public class DeleteRelativeCommandRequest : IRequest<int>
    {
        public int Id { get; set; }
    }
}
