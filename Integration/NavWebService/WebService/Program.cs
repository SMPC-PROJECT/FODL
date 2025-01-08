using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using WebService.APT;
using WebService.Models;

namespace WebService
{
    class Program
    {

        public static AppContext _context = new AppContext();
       private static  string NAVUserName = @"SEMIRARAMINING\HANDSHAKE";
       private static string NAVPassword = "M1ntch0c0l@t3";
        private static string url =  "http://Bacchus.semiraramining.net:7047/bc2019_smpc/WS/Semirara/";
        static void Main(string[] args)
        {
            GetEquipment();
          // GetEquipmentDIM();
           // GetItem();
        }
        private static void GetEquipment()
        {
            try
            {


                Console.WriteLine("Connecting to navision...");
                NavAccess ns = new NavAccess();

                NetworkCredential netCred; Uri uri; ICredentials credentials;
                //ns.Url = "ttp://aprodite.semiraramining.net:7057/BC130_SMPC_TEST/WS/Semirara/Codeunit/NavAccess";
                ns.Url = url + "Codeunit/NavAccess";
                netCred = new NetworkCredential(NAVUserName, NAVPassword);
                uri = new Uri(ns.Url);

                credentials = netCred.GetCredential(uri, "Basic");
                ns.Credentials = credentials;
                ns.PreAuthenticate = true;

                JRVNAVData exportItemData = new JRVNAVData();

                ns.ForFODLEquipment(ref exportItemData);

                if (exportItemData.Equipment != null)
                {
                    foreach (var NavEQ in exportItemData.Equipment)
                    {
                        Console.WriteLine("Reading Equipment records...");
                        var _eq = _context.Equipments.OrderByDescending(r => r.DateModified).AsNoTracking()
                            .FirstOrDefault(r => r.No == NavEQ.No);
                        if (_eq != null)
                        {
                            Console.WriteLine("Updating Equipment records - " + NavEQ.No + "...");
                            _eq.Status =NavEQ.Blocked == "No" ? "Active" : "Inactive";
                            _eq.Name = NavEQ.Name;
                            //_eq.DepartmentCode = NavEQ.DeptCode;
                            _eq.ModelNo = NavEQ.ModelNo;
                            _eq.DateModified = DateTime.Now;
                            _context.Entry(_eq).State = EntityState.Modified;
                            _context.SaveChanges();

                        }
                        else
                        {
                            Console.WriteLine("Inserting Equipment records - " + NavEQ.No + "...");
                            var eq = new Models.Equipment
                            {
                                No = NavEQ.No,
                                Name = NavEQ.Name,
                                DepartmentCode = NavEQ.DeptCode,
                                ModelNo = NavEQ.ModelNo,
                                Status = "Active",
                                DateModified = DateTime.Now
                            };

                            _context.Entry(eq).State = EntityState.Added;
                            _context.SaveChanges();

                        }
                    }
                }
            }
            catch (Exception e)
            {
                System.IO.StreamWriter w = new System.IO.StreamWriter(@"D:\JRV\FODL\FODLNAVEquipError.txt");
                w.WriteLine("Equipments Date = " + DateTime.Now  + "   --- Error = " + e.Message);
                w.Close();
            }
        }

        private static void GetEquipmentDIM()
        {
            try
            {


                Console.WriteLine("Connecting Equipment Nos. Dimension to navision...");
                NavAccess ns = new NavAccess();

                NetworkCredential netCred; Uri uri; ICredentials credentials;
                //ns.Url = "ttp://aprodite.semiraramining.net:7057/BC130_SMPC_TEST/WS/Semirara/Codeunit/NavAccess";
                ns.Url = url + "Codeunit/NavAccess";
                netCred = new NetworkCredential(NAVUserName, NAVPassword);
                uri = new Uri(ns.Url);

                credentials = netCred.GetCredential(uri, "Basic");
                ns.Credentials = credentials;
                ns.PreAuthenticate = true;

                JRVNAVEqNos exportItemData = new JRVNAVEqNos();

                ns.ForFODLDimEQNos(ref exportItemData);

                if (exportItemData.Dimension != null)
                {
                    foreach (var NavEQ in exportItemData.Dimension)
                    {
                        Console.WriteLine("Reading Equipment Dimension records...");
                        var _eq = _context.Equipments.OrderByDescending(r => r.DateModified).AsNoTracking()
                            .FirstOrDefault(r => r.No == NavEQ.Code);
                        if (_eq != null)
                        {
                            Console.WriteLine("Updating DIM records..." + NavEQ.Code);
                            _eq.Status = NavEQ.Blocked == "No" ? "Active" : "Inactive";
                            _eq.Name = NavEQ.Name;
                           // _eq.DepartmentCode = NavEQ.DeptCode;
                           // _eq.ModelNo = NavEQ.ModelNo;
                            _eq.DateModified = DateTime.Now;
                            _context.Entry(_eq).State = EntityState.Modified;
                            _context.SaveChanges();

                        }
                        else
                        {
                            Console.WriteLine("Inserting DIM records..." + NavEQ.Code);
                            var eq = new Models.Equipment
                            {
                                No = NavEQ.Code,
                                Name = NavEQ.Name,
                              //  DepartmentCode = NavEQ.DeptCode,
                             //   ModelNo = NavEQ.ModelNo,
                                Status = "Active",
                                DateModified = DateTime.Now
                            };

                            _context.Entry(eq).State = EntityState.Added;
                            _context.SaveChanges();

                        }
                    }
                }
            }
            catch (Exception e)
            {
                System.IO.StreamWriter w = new System.IO.StreamWriter(@"D:\JRV\FODL\FODLNAVDIMError.txt");
                w.WriteLine("DIM Date = " + DateTime.Now + "   --- Error = " + e.Message);
                w.Close();
            }
        }

        private static void GetItem()
        {
            try
            {
                Console.WriteLine("Connecting Item to navision...");
                NavAccess ns = new NavAccess();

                NetworkCredential netCred; Uri uri; ICredentials credentials;

                ns.Url = url + "Codeunit/NavAccess";
                netCred = new NetworkCredential(NAVUserName, NAVPassword);
                uri = new Uri(ns.Url);

                credentials = netCred.GetCredential(uri, "Basic");
                ns.Credentials = credentials;
                ns.PreAuthenticate = true;

                JRVNavItem exportItemData = new JRVNavItem();

                ns.ForFODLItem(ref exportItemData);

                if (exportItemData.Item != null)
                {
                    foreach (var _item in exportItemData.Item)
                    {
                        Console.WriteLine("Reading Item records...");

 
                        var _eq = _context.Items.OrderByDescending(r => r.DateModified).AsNoTracking()
                            .FirstOrDefault(r => r.No == _item.No);
                        if (_eq != null)
                        {
                            Console.WriteLine("Updating Item records..." + _item.No);
                            _eq.Status = _item.Blocked == "No" ? "Active" : "Deleted";
                            _eq.Description = _item.Description;
                            _eq.Description2 = _item.Description2;
                            _eq.DateModified = DateTime.Now;

                            if (_item.ItemCategoryCode == "FUELLUBE")
                            {
                                _eq.TypeFuel = "OIL-LUBE";
                            }
                            _context.Entry(_eq).State = EntityState.Modified;
                            _context.SaveChanges();

                        }
                        else
                        {

                            Console.WriteLine("Inserting Item records..." + _item.No);
                            var eq = new Models.Item
                            {
                                No = _item.No,
                                Description = _item.Description,
                                Description2 = _item.Description2,
                                Status = "Active",
                                DateModified = DateTime.Now
                            };
                            if (_item.ItemCategoryCode == "FUELLUBE")
                            {
                                eq.TypeFuel = "OIL-LUBE";
                            }
                            _context.Entry(eq).State = EntityState.Added;
                            _context.SaveChanges();

                        }
                    }
                }
            }
            catch (Exception e)
            {
                System.IO.StreamWriter w = new System.IO.StreamWriter(@"D:\JRV\FODL\FODLNAVItemError.txt");
                w.WriteLine("Items Date = " + DateTime.Now + "   --- Error = " + e.Message);
                w.Close();
            }
        }
    }
    
}
