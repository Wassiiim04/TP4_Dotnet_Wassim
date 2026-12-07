using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetTP.Models;

namespace DotnetTP.ViewModels
{
    public class MovieCustomerViewModel
    {
        public Movie Movie { get; set; }
        public List<Customer> Customers { get; set; }
    }
}