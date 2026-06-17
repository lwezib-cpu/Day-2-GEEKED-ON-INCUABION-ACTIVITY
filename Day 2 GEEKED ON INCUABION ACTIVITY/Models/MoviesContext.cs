using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;


namespace Day_2_GEEKED_ON_INCUABION_ACTIVITY.Models
{
	public class MoviesContext: DbContext
	{
        public MoviesContext(): base("SubcritionDatabase")
        {

        }
        public DbSet <Package>packages { get; set; }
        public DbSet <Subscriber>Subscribers { get; set; }
    }
}