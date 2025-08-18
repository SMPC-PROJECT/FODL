using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebService.Models
{
    public class Equipment
    {

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Key]
        [Required]
        public string No { get; set; }
        public string Name { get; set; }

        public string ModelNo { get; set; }

        public string Status { get; set; } = "Active";
        public DateTime? DateModified { get; set; } = DateTime.Now;
        public string DepartmentCode { get; set; }
    }
    public class Item
    {

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Key]
        [Required]
        public string No { get; set; }

        [Required]
        public string Description { get; set; }
        [Display(Name = "Description 2")]

        public string Description2 { get; set; }
        [Display(Name = "Type of Fuel")]

        public string TypeFuel { get; set; }
        [Display(Name = "Description in Liquidation")]

        public string DescriptionLiquidation { get; set; }
        public string DescriptionLiquidation2 { get; set; }
        public string Status { get; set; } = "Active";
        public DateTime? DateModified { get; set; } = DateTime.Now;
    }
}
