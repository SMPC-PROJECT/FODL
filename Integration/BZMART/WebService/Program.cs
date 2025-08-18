using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using WebService.Models;

namespace WebService
{
    class Program
    {

        public static AppContext db = new AppContext();
        // Creates a TextInfo based on the "en-US" culture.
        public static TextInfo myTI = new CultureInfo("en-US", false).TextInfo;
        public static string errorMessage = "";
        public static int errId = 0;
        public static int  Addedcount =0;
        static void Main(string[] args)
        {

            //ServicePointManager.ServerCertificateValidationCallback = (s, c, ch, ssl) =>
            //{
            //    return true;
            //};

            //WebRequest ShiftReq = WebRequest.Create(@"ttps://203.177.41.210/ShiftsByFlag?token=ef4372e23ce89967801809d2d6569c4b3719ef3bbe4e73866eb0712932f8693d&rowID=" + 5567 + "&flag=1");
            //ShiftReq.Method = "POST";
            //ShiftReq.Credentials = new NetworkCredential("bsmartfodl", "gu1@72%1A3Pb");
            //Stream requestStream = ShiftReq.GetRequestStream();
            //requestStream.Close();
            errorMessage = "";
            errId = 0;
            var bsmartE = new BSmartError
            {
                ErrorDate = DateTime.Now,
                ErrMessage = "Waiting to complete"
            };
            db.Entry(bsmartE).State = EntityState.Added;
            db.SaveChanges();

            errId = bsmartE.Id;


            GetBizMartData();


            var bs = db.BSmartErrors.FirstOrDefault(r=>r.Id == errId);
            if (bs != null)
            {
                bs.ErrMessage = Addedcount==0? errorMessage + " 0 record": errorMessage;
                db.Entry(bs).State = EntityState.Modified;
                db.SaveChanges();
            }


            //var bshift = db.BSmartShifts.Where(r=>r.DispenserName==null).ToList();
            //if (bshift != null)
            //{
            //    foreach (var f in bshift)
            //    {
            //        var dis = db.Dispensers.FirstOrDefault(r => r.No == f.DispenserCode);
            //        if (dis !=null)
            //        {
            //            f.DispenserName =string.IsNullOrEmpty(dis.NewName)?dis.Name: dis.NewName;
            //            db.Entry(f).State = EntityState.Modified;
            //            db.SaveChanges();
            //        }
            //    }

            //}

            //var bshift2 = db.FuelOils.Where(r=>r.GeneratedfromBSmart==true).ToList();
            //if (bshift2 != null)
            //{
            //    foreach (var f in bshift2)
            //    {
            //        var dis = db.Dispensers.FirstOrDefault(r => r.No == f.DispenserCode);
            //        if (dis != null)
            //        {
            //            f.DispenserName = string.IsNullOrEmpty(dis.NewName) ? dis.Name : dis.NewName;
            //            db.Entry(f).State = EntityState.Modified;
            //            db.SaveChanges();
            //        }
            //    }

            //}
        }

        private static void GetBizMartData()
        {
            try
            {
               // System.IO.StreamWriter wShift = new System.IO.StreamWriter(@"D:\BSmartShiftWOEq.txt");

               // Console.WriteLine("Connecting to BSmart....");
                errorMessage = "Connecting to BSmart....";
                ServicePointManager.ServerCertificateValidationCallback = (s, c, ch, ssl) =>
                {
                    return true;
                };
                

                //int bShiftId = db.BSmartShifts.Select(p => p.OldId).DefaultIfEmpty(0).Max();

                Console.WriteLine("Collecting all BSmartShifts Data....");
                List<Shift> shifts = new List<Shift>();
                WebRequest reqh = WebRequest.Create(@"https://203.177.41.210/ShiftsByFlag?token=ef4372e23ce89967801809d2d6569c4b3719ef3bbe4e73866eb0712932f8693d&flag=0");
                reqh.Method = "GET";
                reqh.Timeout= Timeout.Infinite;
                reqh.Credentials = new NetworkCredential("bsmartfodl", "gu1@72%1A3Pb");
                HttpWebResponse responseObjh = null;
                responseObjh = (HttpWebResponse)reqh.GetResponse();
                string strresultH = null;
                using (Stream stream = responseObjh.GetResponseStream())
                {
                    StreamReader sr = new StreamReader(stream);
                    strresultH = sr.ReadToEnd();

                    sr.Close();

                    shifts = (List<Shift>)JsonConvert.DeserializeObject(strresultH, typeof(List<Shift>));
                }

                //var BSmartEquipmentId = db.BSmartEquipments.Select(p => p.OldId).DefaultIfEmpty(0).Max();

                //Console.WriteLine("Collecting all BSmartEquipments Data....");
                List<BSEquipment> equipment;
                WebRequest req2 = WebRequest.Create(@"https://203.177.41.210/EquipmentsByFlag?token=ef4372e23ce89967801809d2d6569c4b3719ef3bbe4e73866eb0712932f8693d&flag=0");
                req2.Method = "GET";
                reqh.Timeout = Timeout.Infinite;
                req2.Credentials = new NetworkCredential("bsmartfodl", "gu1@72%1A3Pb");
                HttpWebResponse responseObj2 = null;
                responseObj2 = (HttpWebResponse)req2.GetResponse();
                string strresult2 = null;
                using (Stream stream = responseObj2.GetResponseStream())
                {
                    StreamReader sr = new StreamReader(stream);
                    strresult2 = sr.ReadToEnd();

                    sr.Close();

                    equipment = (List<BSEquipment>)JsonConvert.DeserializeObject(strresult2, typeof(List<BSEquipment>));
                }

                //var vc = equipment.FirstOrDefault(r => r.id == 60763);
              
                // var BSmartItemsId = db.BSmartItems.Select(p => p.OldId).DefaultIfEmpty(0).Max();

               // Console.WriteLine("Collecting all BSmartItems Data....");
                List<BSItem> items;
                WebRequest req = WebRequest.Create(@"https://203.177.41.210/ItemsByFlag?token=ef4372e23ce89967801809d2d6569c4b3719ef3bbe4e73866eb0712932f8693d&flag=0");
                req.Method = "GET";
                req.Credentials = new NetworkCredential("bsmartfodl", "gu1@72%1A3Pb");
                HttpWebResponse responseObj = null;
                reqh.Timeout = Timeout.Infinite;
                responseObj = (HttpWebResponse)req.GetResponse();
                string strresult = null;
                using (Stream stream = responseObj.GetResponseStream())
                {
                    StreamReader sr = new StreamReader(stream);
                    strresult = sr.ReadToEnd();

                    sr.Close();

                    items = (List<BSItem>)JsonConvert.DeserializeObject(strresult, typeof(List<BSItem>));
                }
               // var vcx = items.FirstOrDefault(r => r.id == 60763);

                bool noAdded = true;
                if (shifts != null && shifts.Count()>0)
                {
                    shifts = shifts.OrderBy(r => r.id).Where(r=>r.referenceNo != null).ToList();
                    foreach (var f in shifts)
                    {
                        errorMessage = "Collecting all BSmart Data....";
                        var bShift = db.BSmartShifts.FirstOrDefault(r => r.ReferenceNo == f.referenceNo);

                        if (bShift == null)
                        {
                            //using (var transaction = db.Database.BeginTransaction())
                            //{
                                //try
                                //{
                                    var dis = db.Dispensers.FirstOrDefault(r=>r.No== f.dispenserCode);
                                    var LUB = db.LubeTrucks.FirstOrDefault(r => r.No == f.lubeTruckCode);

                                    //DETAILS
                                    int Line = 1;
                                    var eq = equipment.OrderBy(r=>r.id).Where(r => r.referenceNo == f.referenceNo).ToList();

                                    //var _itemCheck = items.OrderBy(r => r.id).Where(r => r.referenceNo == f.referenceNo).ToList();
                                    if (eq != null)
                                    {
                                        noAdded = false;
                                       // Console.WriteLine("Saving Fuel Oil No = " + f.referenceNo);

                                        var Bfo = new BSmartShift
                                        {
                                            ReferenceNo = f.referenceNo,
                                            Shift = myTI.ToTitleCase(f.shift.ToLower()),
                                            CreatedDate = f.createdDate,
                                            CreatedBy = f.createdBy,
                                            TransactionDate = f.transactionDate,
                                            DispenserCode = dis == null ? "N/A" : f.dispenserCode,
                                            DispenserName = dis == null ? "" : dis.NewName,
                                            LubeTruckCode = LUB == null ? "N/A" : f.lubeTruckCode,
                                            OriginalDate = f.originalDate,
                                            TransferDate = DateTime.Now,
                                            OldId = f.id,
                                            OriginalReferenceNo = f.referenceNo
                                        };

                                        db.Entry(Bfo).State = EntityState.Added;
                                        db.SaveChanges();
                                        Addedcount++;
                                        //   Console.WriteLine("Updating BSMART Shift" + f.referenceNo);

                                        //UPDATE BSMART
                                        WebRequest ShiftReq = WebRequest.Create(@"https://203.177.41.210/ShiftsByFlag?token=ef4372e23ce89967801809d2d6569c4b3719ef3bbe4e73866eb0712932f8693d&rowID=" + f.id + "&flag=1");
                                        ShiftReq.Method = "POST";
                                        ShiftReq.Credentials = new NetworkCredential("bsmartfodl", "gu1@72%1A3Pb");
                                        Stream requestStream = ShiftReq.GetRequestStream();
                                        requestStream.Close();

                                        ShiftReq.GetResponseAsync();
                                        //end update shift

                                        foreach (var equip in eq)
                                        {
                                           
                                           
                                            var _item = items.OrderBy(r => r.id).Where(r => r.detailNo == equip.detailNo && r.referenceNo == equip.referenceNo).ToList();
                                            if (_item != null && _item.Count() > 0)
                                            {
                                                 //   Console.WriteLine("Saving Fuel Oil Details DetailNo = " + equip.detailNo);
                                                    //DOWNLOAD COPY
                                                    var jEq = db.Equipments.FirstOrDefault(r=>r.No == equip.equipmentNo);
                                                    var jdriver = db.Drivers.FirstOrDefault(r => r.IdNumber == equip.driverIdNumber);
                                        Addedcount++;
                                        var Bfod = new BSmartEquipment
                                                    {
                                                        DetailNo = equip.detailNo,
                                                        LocationNo = dis == null ? "N/A" : dis.LocationCode,
                                                        EquipmentNo = equip.equipmentNo == "IBUTTON" ? "IBUTTON" : jEq ==null? "001" : equip.equipmentNo,
                                                        BSmartShiftId = Bfo.Id,
                                                        CreatedDate = equip.createdDate.GetValueOrDefault(),
                                                        DriverIdNumber = jdriver == null ? "0000000" : equip.driverIdNumber,
                                                        OldId = equip.id
                                                    };
                                                    db.Entry(Bfod).State = EntityState.Added;
                                                    db.SaveChanges();

                                                  //  Console.WriteLine("Updating BSMART Equipment" + equip.detailNo);

                                                    //UPDATE BSMART EQUIPMENT
                                                    WebRequest EQReq = WebRequest.Create(@"https://203.177.41.210/EquipmentsByFlag?token=ef4372e23ce89967801809d2d6569c4b3719ef3bbe4e73866eb0712932f8693d&rowID=" + equip.id + "&flag=1");
                                                    EQReq.Method = "POST";
                                                    EQReq.Credentials = new NetworkCredential("bsmartfodl", "gu1@72%1A3Pb");
                                                    Stream EQStream = EQReq.GetRequestStream();
                                                    EQStream.Close();

                                                    EQReq.GetResponseAsync();
                                                    //END UPDATE BSMART EQUIPMENT

                                                    Line++;
                                               
                                                    foreach (var i in _item)
                                                    {
                                                      //  Console.WriteLine("Saving Fuel Oil Details Item ItemNo = " + i.itemNo);
                                                        //DOWNLOAD COPY
                                                        var jItem = db.Items.FirstOrDefault(r => r.No == i.itemNo);
                                                        var jcOMPcODE = db.Components.FirstOrDefault(r => r.Code == i.componentCode);
                                                        var Bsub = new BSmartItem
                                                        {
                                                            ItemNo = jItem ==null ? "N/A" : i.itemNo,
                                                            ComponentCode = jcOMPcODE == null ? "N/A" : i.componentCode,
                                                            VolumeQty = i.quantity,
                                                            TimeInput = i.timeInput,
                                                            BSmartEquipmentId = Bfod.Id,
                                                            OldId = i.id
                                                        };
                                                        db.Entry(Bsub).State = EntityState.Added;
                                                        db.SaveChanges();
                                            Addedcount++;
                                            //Console.WriteLine("Updating BSMART Item" + i.itemNo);
                                            //UPDATE BSMART ITEM
                                            WebRequest iTEMReq = WebRequest.Create(@"https://203.177.41.210/ItemsByFlag?token=ef4372e23ce89967801809d2d6569c4b3719ef3bbe4e73866eb0712932f8693d&rowID=" + i.id + "&flag=1");
                                                        iTEMReq.Method = "POST";
                                                        iTEMReq.Credentials = new NetworkCredential("bsmartfodl", "gu1@72%1A3Pb");
                                                        Stream iTEMStream = iTEMReq.GetRequestStream();
                                                        iTEMStream.Close();

                                                        iTEMReq.GetResponseAsync();
                                                        //END UPDATE BSMART ITEM
                                                }
                                            }
                                            else
                                            {
                                               // Console.WriteLine("No Item for  Fuel Oil Details DetailNo = " + equip.detailNo);
                                            }
                                        }

                                       // transaction.Commit();
                                    }
                        }
                        else
                        {
                            //Console.WriteLine("Updating Existing BSMART Shift" + f.referenceNo);
                            //UPDATE BSMART
                            WebRequest ShiftReq = WebRequest.Create(@"https://203.177.41.210/ShiftsByFlag?token=ef4372e23ce89967801809d2d6569c4b3719ef3bbe4e73866eb0712932f8693d&rowID=" + f.id + "&flag=1");
                            ShiftReq.Method = "POST";
                            ShiftReq.Credentials = new NetworkCredential("bsmartfodl", "gu1@72%1A3Pb");
                            Stream requestStream = ShiftReq.GetRequestStream();
                            requestStream.Close();

                            ShiftReq.GetResponse();

                            //end update shift
                            Addedcount++;
                            CreateNewRef(equipment.Where(r => r.referenceNo == f.referenceNo).ToList(), items.Where(r => r.referenceNo == f.referenceNo).ToList());

                        }
                    }

                    if (noAdded == true)
                    {
                        errorMessage = "No header data to collect";
                        CreateNewRef(equipment, items);
                    }
                }
                else
                {
                    errorMessage = "No header data to collect";
                    CreateNewRef(equipment, items);
                }

                errorMessage = "Task Completed";
            }        
            catch(Exception x)
            {
                string err = x.InnerException == null ? x.Message : x.InnerException.InnerException == null ? x.InnerException.Message : x.InnerException.InnerException.Message;
                errorMessage = err;

               System.IO.StreamWriter w = new System.IO.StreamWriter(@"D:\BSmartErr.txt");
                w.WriteLine("Error Date = " + DateTime.Now + " - Message = " + err);
                w.Close();
            }
        }
        private static void CreateNewRef(List<BSEquipment> equipment, List<BSItem> items)
        {
            //DETAILS
            //System.IO.StreamWriter wEq = new System.IO.StreamWriter(@"D:\BSmartShiftWOEq.txt");
            int Line = 1;
           // int JRV = 0;
            var eq = equipment.ToList();
            if (eq != null && eq.Count() > 0 && items.Count()>0)
            {
                errorMessage = "Collecting all BSmart Data....";
                foreach (var equip in eq)
                {
                    try
                    {
                           
                        var TblEquip = db.BSmartEquipments.FirstOrDefault(r => r.OldId == equip.id);
                        var _item = items.Where(r => r.detailNo == equip.detailNo && r.referenceNo == equip.referenceNo).ToList();
                        if (TblEquip == null && (_item != null && _item.Count() > 0))
                        {
                            var bShift = db.BSmartShifts.OrderByDescending(r=>r.Id).Where(r => r.OriginalReferenceNo == equip.referenceNo).FirstOrDefault();
                            if (bShift != null)
                            {
                                var dataCount = db.BSmartShifts.Count(r => r.OldId == bShift.OldId) + 1;

                                var dis = db.Dispensers.FirstOrDefault(r => r.No == bShift.DispenserCode);
                                //DOWNLOAD COPY
                                if (bShift.FuelOilId > 0)
                                {
                                    Addedcount++;
                                    //Console.WriteLine("Saving Fuel Oil No_ = " + equip.referenceNo);
                                    bShift = new BSmartShift
                                    {
                                        ReferenceNo = bShift.ReferenceNo + "-" + dataCount,
                                        Shift = bShift.Shift,
                                        CreatedDate = bShift.CreatedDate,
                                        CreatedBy = bShift.CreatedBy,
                                        TransactionDate = bShift.TransactionDate,
                                        DispenserCode = bShift.DispenserCode,
                                        DispenserName = dis == null ? "" : dis.NewName,
                                        LubeTruckCode = bShift.LubeTruckCode,
                                        OriginalDate = bShift.OriginalDate,
                                        TransferDate = DateTime.Now,
                                        OldId = bShift.OldId,
                                        OriginalReferenceNo = bShift.ReferenceNo
                                    };

                                    db.Entry(bShift).State = EntityState.Added;
                                    db.SaveChanges();
                                }

                                //Console.WriteLine("Saving Fuel Oil Details DetailNo = " + equip.detailNo);

                                //DOWNLOAD COPY
                                var jEq = db.Equipments.FirstOrDefault(r => r.No == equip.equipmentNo);
                                var jdriver = db.Drivers.FirstOrDefault(r => r.IdNumber == equip.driverIdNumber);
                                // var jLoc = db.Locations.FirstOrDefault(r => r.No == equip.locationNo);
                                var Bfod = new BSmartEquipment
                                {
                                    DetailNo = equip.detailNo,
                                    LocationNo = dis == null ? "N/A" : dis.LocationCode,
                                    EquipmentNo = equip.equipmentNo == "IBUTTON" ? "IBUTTON" : jEq == null ? "001" : equip.equipmentNo,
                                    BSmartShiftId = bShift.Id,
                                    CreatedDate = equip.createdDate.GetValueOrDefault(),
                                    DriverIdNumber = jdriver == null ? "0000000" : equip.driverIdNumber,
                                    OldId = equip.id
                                };
                                db.Entry(Bfod).State = EntityState.Added;
                                db.SaveChanges();

                                //UPDATE BSMART EQUIPMENT
                                //Console.WriteLine("Updating BSMART Equipment" + equip.detailNo);
                                WebRequest EQReq = WebRequest.Create(@"https://203.177.41.210/EquipmentsByFlag?token=ef4372e23ce89967801809d2d6569c4b3719ef3bbe4e73866eb0712932f8693d&rowID=" + equip.id + "&flag=1");
                                EQReq.Method = "POST";
                                EQReq.Credentials = new NetworkCredential("bsmartfodl", "gu1@72%1A3Pb");
                                Stream EQStream = EQReq.GetRequestStream();
                                EQStream.Close();

                                EQReq.GetResponse();
                                //END UPDATE BSMART EQUIPMENT

                                Line++;

                                    
                                if (_item != null && _item.Count() > 0)
                                {
                                    foreach (var i in _item)
                                    {
                                        var tblItem = db.BSmartItems.FirstOrDefault(r => r.OldId == i.id);
                                        if (tblItem == null)
                                        {
                                           // Console.WriteLine("Saving Fuel Oil Details Item ItemNo = " + i.itemNo);
                                            //DOWNLOAD COPY
                                            var jItem = db.Items.FirstOrDefault(r => r.No == i.itemNo);
                                            var jcOMPcODE = db.Components.FirstOrDefault(r => r.Code == i.componentCode);
                                            var Bsub = new BSmartItem
                                            {
                                                ItemNo = jItem == null ? "N/A" : i.itemNo,
                                                ComponentCode = jcOMPcODE == null ? "N/A" : i.componentCode,
                                                VolumeQty = i.quantity,
                                                TimeInput = i.timeInput,
                                                BSmartEquipmentId = Bfod.Id,
                                                OldId = i.id
                                            };
                                            db.Entry(Bsub).State = EntityState.Added;
                                            db.SaveChanges();

                                            //Console.WriteLine("Updating BSMART Item" + i.itemNo);
                                            //UPDATE BSMART ITEM
                                            WebRequest iTEMReq = WebRequest.Create(@"https://203.177.41.210/ItemsByFlag?token=ef4372e23ce89967801809d2d6569c4b3719ef3bbe4e73866eb0712932f8693d&rowID=" + i.id + "&flag=1");
                                            iTEMReq.Method = "POST";
                                            iTEMReq.Credentials = new NetworkCredential("bsmartfodl", "gu1@72%1A3Pb");
                                            Stream iTEMStream = iTEMReq.GetRequestStream();
                                            iTEMStream.Close();

                                            iTEMReq.GetResponse();
                                            //END UPDATE BSMART ITEM
                                        }
                                        else
                                        {
                                            //Console.WriteLine("Updating Existing BSMART Item" + i.itemNo);
                                            //UPDATE BSMART ITEM
                                            WebRequest iTEMReq = WebRequest.Create(@"https://203.177.41.210/ItemsByFlag?token=ef4372e23ce89967801809d2d6569c4b3719ef3bbe4e73866eb0712932f8693d&rowID=" + i.id + "&flag=1");
                                            iTEMReq.Method = "POST";
                                            iTEMReq.Credentials = new NetworkCredential("bsmartfodl", "gu1@72%1A3Pb");
                                            Stream iTEMStream = iTEMReq.GetRequestStream();
                                            iTEMStream.Close();

                                            iTEMReq.GetResponse();
                                            //END UPDATE BSMART ITEM
                                           // Console.WriteLine("Existing ItemNo = " + i.itemNo);
                                        }
                                    }                                     
                                }

                                //  transaction.Commit();

                            }
                        }
                        else
                        {
                          //      JRV= JRV+1;
                       // Console.WriteLine("TOTAL EQUIPMENT" + JRV);
                        //UPDATE BSMART EQUIPMENT
                       // Console.WriteLine("Updating Existing BSMART Equipment" + equip.detailNo);
                                WebRequest EQReq = WebRequest.Create(@"https://203.177.41.210/EquipmentsByFlag?token=ef4372e23ce89967801809d2d6569c4b3719ef3bbe4e73866eb0712932f8693d&rowID=" + equip.id + "&flag=1");
                                EQReq.Method = "POST";
                                EQReq.Credentials = new NetworkCredential("bsmartfodl", "gu1@72%1A3Pb");
                                Stream EQStream = EQReq.GetRequestStream();
                                EQStream.Close();

                                EQReq.GetResponse();
                            //END UPDATE BSMART EQUIPMENT
                            Addedcount++;
                            if (_item != null && _item.Count() > 0)
                                {
                                    foreach (var i in _item)
                                    {
                                        var tblItem = db.BSmartItems.FirstOrDefault(r => r.OldId == i.id);
                                        if (tblItem == null)
                                        {
                                           // Console.WriteLine("Saving Fuel Oil Details Item ItemNo = " + i.itemNo);
                                            //DOWNLOAD COPY
                                            var jItem = db.Items.FirstOrDefault(r => r.No == i.itemNo);
                                            var jcOMPcODE = db.Components.FirstOrDefault(r => r.Code == i.componentCode);
                                            var Bsub = new BSmartItem
                                            {
                                                ItemNo = jItem == null ? "N/A" : i.itemNo,
                                                ComponentCode = jcOMPcODE == null ? "N/A" : i.componentCode,
                                                VolumeQty = i.quantity,
                                                TimeInput = i.timeInput,
                                                BSmartEquipmentId = equip.id,
                                                OldId = i.id
                                            };
                                            db.Entry(Bsub).State = EntityState.Added;
                                            db.SaveChanges();

                                          //  Console.WriteLine("Updating BSMART Item" + i.itemNo);
                                            //UPDATE BSMART ITEM
                                            WebRequest iTEMReq = WebRequest.Create(@"https://203.177.41.210/ItemsByFlag?token=ef4372e23ce89967801809d2d6569c4b3719ef3bbe4e73866eb0712932f8693d&rowID=" + i.id + "&flag=1");
                                            iTEMReq.Method = "POST";
                                            iTEMReq.Credentials = new NetworkCredential("bsmartfodl", "gu1@72%1A3Pb");
                                            Stream iTEMStream = iTEMReq.GetRequestStream();
                                            iTEMStream.Close();

                                            iTEMReq.GetResponse();
                                        //END UPDATE BSMART ITEM
                                    }
                                        else
                                        {
                                           // Console.WriteLine("Updating Existing BSMART Item" + i.itemNo);
                                            //UPDATE BSMART ITEM
                                            WebRequest iTEMReq = WebRequest.Create(@"https://203.177.41.210/ItemsByFlag?token=ef4372e23ce89967801809d2d6569c4b3719ef3bbe4e73866eb0712932f8693d&rowID=" + i.id + "&flag=1");
                                            iTEMReq.Method = "POST";
                                            iTEMReq.Credentials = new NetworkCredential("bsmartfodl", "gu1@72%1A3Pb");
                                            Stream iTEMStream = iTEMReq.GetRequestStream();
                                            iTEMStream.Close();

                                            iTEMReq.GetResponse();
                                            //END UPDATE BSMART ITEM
                                            //Console.WriteLine("Existing ItemNo = " + i.itemNo);
                                        }
                                    }
                                }
                        }

                    //  wEq.Close();
                    }
                    catch (Exception x)
                    {
                        // transaction.Rollback();
                        string err = x.InnerException == null ? x.Message : x.InnerException.InnerException == null ? x.InnerException.Message : x.InnerException.InnerException.Message;
                        System.IO.StreamWriter w = new System.IO.StreamWriter(@"D:\BSmartErr.txt");
                        w.WriteLine("Error Date = " + DateTime.Now + " - Message =" + err);
                        w.Close();
                    }
                }
            }
            else if(items!=null && items.Count() > 0)
            {
                errorMessage = "Collecting all BSmart Data....";
                foreach (var i in items)
                {
                    var tblItem = db.BSmartItems.FirstOrDefault(r => r.OldId == i.id);
                    if (tblItem == null)
                    {
                        var bsEq = db.BSmartEquipments.FirstOrDefault(r => r.DetailNo == i.detailNo);
                        if (bsEq != null)
                        {
                            //Console.WriteLine("Saving Fuel Oil Details Item ItemNo = " + i.itemNo);
                            //DOWNLOAD COPY
                            var jItem = db.Items.FirstOrDefault(r => r.No == i.itemNo);
                            var jcOMPcODE = db.Components.FirstOrDefault(r => r.Code == i.componentCode);
                            var Bsub = new BSmartItem
                            {
                                ItemNo = jItem == null ? "N/A" : i.itemNo,
                                ComponentCode = jcOMPcODE == null ? "N/A" : i.componentCode,
                                VolumeQty = i.quantity,
                                TimeInput = i.timeInput,
                                BSmartEquipmentId = bsEq.Id,
                                OldId = i.id
                            };
                            db.Entry(Bsub).State = EntityState.Added;
                            db.SaveChanges();
                           
                        }

                        Addedcount++;
                        //Console.WriteLine("Updating BSMART Item" + i.itemNo);
                        //UPDATE BSMART ITEM
                        WebRequest iTEMReq = WebRequest.Create(@"https://203.177.41.210/ItemsByFlag?token=ef4372e23ce89967801809d2d6569c4b3719ef3bbe4e73866eb0712932f8693d&rowID=" + i.id + "&flag=1");
                        iTEMReq.Method = "POST";
                        iTEMReq.Credentials = new NetworkCredential("bsmartfodl", "gu1@72%1A3Pb");
                        Stream iTEMStream = iTEMReq.GetRequestStream();
                        iTEMStream.Close();

                        iTEMReq.GetResponse();
                        //END UPDATE BSMART ITEM
                    }
                    else
                    {
                        //Console.WriteLine("Updating Existing BSMART Item" + i.itemNo);
                        //UPDATE BSMART ITEM
                        WebRequest iTEMReq = WebRequest.Create(@"https://203.177.41.210/ItemsByFlag?token=ef4372e23ce89967801809d2d6569c4b3719ef3bbe4e73866eb0712932f8693d&rowID=" + i.id + "&flag=1");
                        iTEMReq.Method = "POST";
                        iTEMReq.Credentials = new NetworkCredential("bsmartfodl", "gu1@72%1A3Pb");
                        Stream iTEMStream = iTEMReq.GetRequestStream();
                        iTEMStream.Close();

                        iTEMReq.GetResponse();
                        Addedcount++;
                        //END UPDATE BSMART ITEM
                        //Console.WriteLine("Existing ItemNo = " + i.itemNo);
                    }
                }
            }


        }

    }
}