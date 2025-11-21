using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoList.Domain.Exceptions;

namespace TodoList.Domain.ValueObjects
{
    public record Progression
    {
        public DateTime Date { get; init; }
        public decimal Percent { get; init; }

        public Progression(DateTime Date, decimal Percent)
        {
            if (Percent <= 0 || Percent >= 100)
            {
                throw new DomainException("The percentaje of a progression must be greater than 0 and lesser than 100.");
            }

            this.Date = Date;
            this.Percent = Percent;
        }
    }
}