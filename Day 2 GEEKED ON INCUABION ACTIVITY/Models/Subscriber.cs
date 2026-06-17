using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Day_2_GEEKED_ON_INCUABION_ACTIVITY.Models
{
	public class Subscriber
	{
        [Required]
        public string Subscriber_ID { get; set; }

        [Required]
        public string Subscriber_Name { get; set; }

        [Required]
        [EmailAddress]
        public string Subscriber_Email { get; set; }

        [Required]
        public int MonthsSubscribed { get; set; }

        [Required]
        public double SubscriptionFee { get; set; }

        public Package Package { get; set; }
        public string Package_ID { get; set; }

        public string GetPackageName()
        {
            using (MoviesContext DB = new MoviesContext())
            {
                var packageName = (from P in DB.packages
                                   where P.Package_ID == Package_ID
                                   select P.Package_Name).SingleOrDefault();

                return packageName ?? "Unknown";
            }
        }

        public double CalculateFee()
        {
            string packageName = GetPackageName();
            double fee = 0;

            if (packageName == "Standard")
            {
                fee = MonthsSubscribed * 80;
            }
            else if (packageName == "Premium Package")
            {
                fee = MonthsSubscribed * 150;
            }

            SubscriptionFee = fee;
            return fee;
        }
    }
}