using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DotnetTP.Models
{
    public class Rental
    {
        public int Id { get; set; }

        public int MovieId { get; set; }

        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        public DateTime RentedAt { get; set; }
    }
}