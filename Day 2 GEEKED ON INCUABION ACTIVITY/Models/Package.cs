using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Day_2_GEEKED_ON_INCUABION_ACTIVITY.Models
{
	public class Package
	{
		[Required]
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public string Package_ID { get; set; }
		public string Package_Name { get; set; }
	}
}