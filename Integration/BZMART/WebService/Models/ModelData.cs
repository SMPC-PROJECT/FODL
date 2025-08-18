using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebService.Models
{
    #region VIEWMODEL
    public class Shift
    {
        public int apiMidShiftId { get; set; }
        public DateTime apiMidShiftDatetime { get; set; }
        public string referenceNo { get; set; }
        public string shift { get; set; }
        public DateTime createdDate { get; set; }
        public string createdBy { get; set; }
        public string status { get; set; }
        public string dispenserCode { get; set; }
        public string lubeTruckCode { get; set; }
        public DateTime transactionDate { get; set; }
        public int id { get; set; }
        public DateTime originalDate { get; set; }

    }
    class BSItem
    {
        public string apiMidItemId { get; set; }
        public DateTime? apiMidItemDatetime { get; set; }
        public DateTime timeInput { get; set; }
        public string itemNo { get; set; }
        public string componentCode { get; set; }
        public decimal quantity { get; set; }
        public string detailNo { get; set; }
        public string status { get; set; }
        public int id { get; set; }
        public string createdBy { get; set; }
        public string referenceNo { get; set; }
    }
    public class BSEquipment
    {
        public string apiMidEquipmentId { get; set; }
        public DateTime? apiMidEquipmentDatetime { get; set; }
        public DateTime? createdDate { get; set; }
        public string equipmentNo { get; set; }
        public string locationNo { get; set; }
        public string referenceNo { get; set; }
        public string status { get; set; }
        public decimal? smr { get; set; }
        public string signature { get; set; }
        public int id { get; set; }
        public string createdBy { get; set; }
        public string driverIdNumber { get; set; }
        public string detailNo { get; set; }
        public string apiSrcEquipmentId { get; set; }
    }
    #endregion

    #region FODL

    public class FuelOil
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string ReferenceNo { get; set; }
        public string Shift { get; set; }

        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string DispenserCode { get; set; }

        public string LubeTruckCode { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Status { get; set; } = "Active";
        public DateTime TransferDate { get; set; }
        public string TransferredBy { get; set; }
        public int OldId { get; set; }
        public string SourceReferenceNo { get; set; }
        public DateTime OriginalDate { get; set; }
        public string BatchName { get; set; }
        public bool GeneratedfromBSmart { get; set; }
        public string DispenserName { get; set; }

    }
    public class FuelOilDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string EquipmentNo { get; set; }
        public string LocationNo { get; set; }
        public decimal? SMR { get; set; }

        public string Signature { get; set; }
        public string Status { get; set; } = "Active";
        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; }
        public int FuelOilId { get; set; }
        public int OldId { get; set; }
        public string DriverIdNumber { get; set; }

        [Display(Name = "Detail No")]
        public string DetailNo { get; set; }

        [Display(Name = "Old Detail No")]
        public string OldDetailNo { get; set; }


        [Display(Name = "Job Card No.")]
        public string JobCardNo { get; set; }
    }
    public class FuelOilSubDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public DateTime TimeInput { get; set; }
        public string ItemNo { get; set; }
        public string ComponentCode { get; set; }
        public decimal VolumeQty { get; set; }
        public int FuelOilDetailId { get; set; }
        public virtual FuelOilDetail FuelOilDetails { get; set; }
        public string Status { get; set; } = "Active";
        public int OldId { get; set; }
        public string OldFuelOilDetailNo { get; set; }

    }
    public class NoSeries
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string LastNoUsed { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }
    }
    public class Dispenser
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Key]
        public string No { get; set; }
        public string Name { get; set; }
        public string NewName { get; set; }
        public string Status { get; set; } 
        public DateTime? DateModified { get; set; }
        public string LocationCode { get; set; }
    }
    public class LubeTruck
    {

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Key]
        public string No { get; set; }
        public string OldId { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public DateTime? DateModified { get; set; }
        public string LocationCode { get; set; }
    }
    public class Driver
    {

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        [Key]
        public string IdNumber { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string Status { get; set; }
        public DateTime? DateModified { get; set; } 
    }
    public class Item
    {

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Key]
        public string No { get; set; }
        public string Description { get; set; }
        public string Description2 { get; set; }
        public string TypeFuel { get; set; }
        public string DescriptionLiquidation { get; set; }
        public string DescriptionLiquidation2 { get; set; }
        public string Status { get; set; } 
        public DateTime? DateModified { get; set; } 
    }
    public class Equipment
    {

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Key]
        public string No { get; set; }
        public string Name { get; set; }
        public string ModelNo { get; set; }
        public string DepartmentCode { get; set; }
        public string FuelCodeDiesel { get; set; }
        public string FuelCodeOil { get; set; }
        public string Status { get; set; }
        public DateTime? DateModified { get; set; } 

    }
    public class Location
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }


        public string No { get; set; }


        public string List { get; set; }

        public string OfficeCode { get; set; }
        public string Status { get; set; } 
        public DateTime? DateModified { get; set; }
    }
    public class Component
    {

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Key]
        public string Code { get; set; }


        public string Description { get; set; }
        public string Status { get; set; } 
        public DateTime DateModified { get; set; }
    }

    #endregion

    #region BSMART
    public class BSmartShift
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string ReferenceNo { get; set; }
        public string Shift { get; set; }

        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string DispenserCode { get; set; }
        public string DispenserName { get; set; }
        public string LubeTruckCode { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Status { get; set; }
        public DateTime TransferDate { get; set; }
        public string TransferredBy { get; set; }
        public string SourceReferenceNo { get; set; }
        public DateTime OriginalDate { get; set; }
        public string BatchName { get; set; }
        public int FuelOilId { get; set; }
        public int OldId { get; set; }
        public string OriginalReferenceNo { get; set; }
    }
    public class BSmartEquipment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string EquipmentNo { get; set; }
        public string LocationNo { get; set; }
        public decimal? SMR { get; set; }

        public string Signature { get; set; }
        public string Status { get; set; }
        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; }
        public int FuelOilId { get; set; }
        public int BSmartShiftId { get; set; }
      //  public virtual BSmartShift BSmartShift { get; set; }
        public int OldId { get; set; }
        public string DriverIdNumber { get; set; }

        [Display(Name = "Detail No")]
        public string DetailNo { get; set; }

        [Display(Name = "Old Detail No")]
        public string OldDetailNo { get; set; }
        public DateTime TransferredDate { get; set; } = DateTime.Now;
    }
    public class BSmartItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public DateTime TimeInput { get; set; }
        public string ItemNo { get; set; }
        public string ComponentCode { get; set; }
        public decimal VolumeQty { get; set; }
        public int BSmartEquipmentId { get; set; }
        public string Status { get; set; } = "Active";
        public int OldId { get; set; }
        public string OldFuelOilDetailNo { get; set; }
        public DateTime TransferredDate { get; set; } = DateTime.Now;
    }
    public class BSmartError
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public DateTime ErrorDate { get; set; }
        public string ErrMessage { get; set; }
    }
    #endregion
}
