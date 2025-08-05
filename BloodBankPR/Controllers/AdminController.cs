using BloodBankPR.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;


namespace BloodBankPR.Controllers
{
    public class AdminController : Controller
    {
        public readonly BloodBankDbContext _context;
        public AdminController(BloodBankDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Admin")
            {
                //dashboard and stastics in website
            ViewBag.siteUser     = _context.User.Count();
            ViewBag.units = _context.BloodUnits.Sum(x => x.Qtn);
            ViewBag.donation     = _context.DonationRequest.Count();
            ViewBag.bloodRequest = _context.BloodUnitsRequests.Count();

            ViewBag.donationInMonth = _context.DonationRequest.Where
                (x => x.DateTime > System.DateTime.Now.AddMonths(-1)).Count();
            ViewBag.unitsInMonth = _context.BloodUnitsRequests.Where
               (x => x.DateTime > System.DateTime.Now.AddMonths(-1)).Count();
            return View();
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult DonationRequest()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Admin")
            {
                //All Donation Request
            var donationRequest =_context.DonationRequest.ToList();
            var bloodType = _context.BloodType.ToList();    
            var users = _context.User.ToList();
            var bloodBank = _context.BloodBankLoactions.ToList();

            //Determine how is Request to recive donation via our portal 

            var innerJoin = from d in donationRequest
                            join
                          b in bloodType on d.RequiredBloodTypeId equals b.BloodTypeId
                            join u in users on d.UserId equals u.UserId

                            select new DonationRequestDetails
                            {
                                User = u,
                                BloodType = b,
                                DonationRequests = d
                            };

            ViewBag.bloodType = _context.BloodType.ToList();
            return View(innerJoin);
            }
            return RedirectToAction("Index", "Home");
        }

        public IActionResult UnitBloodRequest()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Admin")
            {
                //All Donation Request
             var boodUnitRequest = _context.BloodUnitsRequests.ToList();
            var bloodType = _context.BloodType.ToList();
            var users = _context.User.ToList();
            var bloodBank = _context.BloodBankLoactions.ToList();

            //Determine how is Request to recive donation via our portal 

            var innerJoin = from bu in boodUnitRequest
                            join
                            b in bloodType on bu.BloodTypeId equals b.BloodTypeId
                            join u in users on bu.UserId equals u.UserId

                            select new BloodUnitRequestDetails
                            {
                                User = u,
                                BloodType = b,
                                BloodUnitRequest = bu
                            };

            ViewBag.bloodType = _context.BloodType.ToList();
            return View(innerJoin);
            }
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Donations(int id)
        {

            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Admin")
            {
                //All unit Blood Request
             var donationRequest = _context.DonationRequest.Where(x=>x.DonationRequestId== id).ToList();
            var bloodType = _context.BloodType.ToList();
            var users = _context.User.ToList();
            var bloodBank = _context.BloodBankLoactions.ToList();

            //Determine how is Request to recive donation via our portal 

            var innerJoin = from d in donationRequest
                            join
                             b in bloodType on d.RequiredBloodTypeId equals b.BloodTypeId
                            join u in users on d.UserId equals u.UserId

                            select new DonationRequestDetails
                            {
                                User = u,
                                BloodType = b,
                                DonationRequests = d
                            };

            var donation= _context.Donation.Where(d => d.DonationRequestId == id && d.IsApproved == true).ToList();

            ViewBag.donationList = from d in donation
                                   join u in users
                                   on d.UserId equals u.UserId
                                   select new DonationListDetails
                                   {
                                       User=u,
                                       Donation=d
                                   };
            

            if(innerJoin.Count()>0)
            return View(innerJoin.ElementAt(0));
            else
            return NotFound();

            }
            return RedirectToAction("Index", "Home");
        }

       
        public IActionResult AvailableUnits()
        {

            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Admin")
            {
                //AvailableUnits 
                ViewBag.oNeg = _context.BloodUnits.Where(x => x.BloodTypeId == 1).First().Qtn;
            ViewBag.oPlus = _context.BloodUnits.Where(x => x.BloodTypeId == 2).First().Qtn;
            ViewBag.bNeg = _context.BloodUnits.Where(x => x.BloodTypeId == 3).First().Qtn;
            ViewBag.bPlus = _context.BloodUnits.Where(x => x.BloodTypeId == 4).First().Qtn;
            ViewBag.abNeg = _context.BloodUnits.Where(x => x.BloodTypeId == 5).First().Qtn;
            ViewBag.abPlus = _context.BloodUnits.Where(x => x.BloodTypeId == 6).First().Qtn;
            ViewBag.aPlus = _context.BloodUnits.Where(x => x.BloodTypeId == 7).First().Qtn;
            ViewBag.aNeg = _context.BloodUnits.Where(x => x.BloodTypeId == 8).First().Qtn;

            return View();
            }
            return RedirectToAction("Index", "Home");
        }


        public IActionResult Doctors()
        {

            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Admin")
            {
                //Doctors 
                return View(_context.User.Where(x=>x.UserTypeId==2).ToList());
            }
            return RedirectToAction("Index", "Home");
        }

        public IActionResult InsertDoctors()
        {
            //Doctors 
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Admin")
            {
                return View();
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult InsertDoctor(string fname,string lname,string email
            ,string address,string phone,DateTime birthDate,string password)
        {
           
            //Insert 
            User newBloodBankDoctor = new User();
            newBloodBankDoctor.Name = fname + "  " + lname;
            newBloodBankDoctor.Email = email;
            newBloodBankDoctor.Address = address;
            newBloodBankDoctor.Phone = phone;
            newBloodBankDoctor.BirthDate = birthDate;
            //newBloodBankDoctor.BloodTypeId = bloodTypeId;

            newBloodBankDoctor.UserTypeId = 2;
            _context.Add(newBloodBankDoctor);
            _context.SaveChanges();
            Login login = new Login();
            login.Username = GetSecureString(email);
            login.Password = GetSecureString(phone);
            login.UserId = _context.User.OrderByDescending(x => x.UserId).FirstOrDefault().UserId;
            _context.Add(login);
            _context.SaveChanges();
            return RedirectToAction("Doctors");
        }

       
        public IActionResult UpdateDoctor(int id)
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Admin")
            {
                //update
                var user = _context.User.Where(x => x.UserId == id).SingleOrDefault();
            if(user != null)
            {
                ViewData["Datum"] = user.BirthDate.Value.ToShortDateString();
                return View(user);
            }
            return RedirectToAction("Doctors");
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult UpdateDoctor(int id
            , string address, string phone, string password)
        {
            //update
            var user = _context.User.Where(x => x.UserId == id).SingleOrDefault();
            if (user != null)
            {
               
                
                user.Address = address;
                user.Phone = phone;
                _context.Update(user);
                _context.SaveChanges();
            }
            return RedirectToAction("Doctors");
        }

        public IActionResult RemoveDoctor(int id)
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Admin")
            {
             var logim = _context.Login.Where(y => y.UserId == id).SingleOrDefault();
             var user = _context.User.Where(x => x.UserId == id).SingleOrDefault();
            if (user != null && logim!=null)
            {
                    _context.Remove(logim);
                    _context.SaveChanges();
                    _context.Remove(user);
               _context.SaveChanges();
             }
            return RedirectToAction("Doctors");
            }
            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public IActionResult FillteringDonationRequest(string reqName,int qtn , int bloodTypeId)
        {
            var donationRequest = _context.DonationRequest.ToList();
            var bloodType = _context.BloodType.ToList();
            var users = _context.User.ToList();
            var bloodBank = _context.BloodBankLoactions.ToList();

            //Determine how is Request to recive donation via our portal 
            if (reqName != null && !(reqName.Equals("")))
            {
                users = users.Where(u=>u.Name.Contains(reqName)).ToList();
            }
            if(qtn > 0)
            {
                donationRequest= donationRequest.Where(d=>d.RequiredUnit == qtn).ToList();
            }
            if (bloodTypeId != 0)
            {
                bloodType= bloodType.Where(b=>b.BloodTypeId==bloodTypeId).ToList();
            }

            var innerJoin = from d in donationRequest
                            join
                          b in bloodType on d.RequiredBloodTypeId equals b.BloodTypeId
                            join u in users on d.UserId equals u.UserId

                            select new DonationRequestDetails
                            {
                                User = u,
                                BloodType = b,
                                DonationRequests = d
                            };

            ViewBag.bloodType = _context.BloodType.ToList();
            return View("DonationRequest", innerJoin);
            //return View();
        }
        [HttpPost]
        public IActionResult FillteringUnitBloodRequest(string reqName, int qtn, int bloodTypeId)
        {
            var boodUnitRequest = _context.BloodUnitsRequests.ToList();
            var bloodType = _context.BloodType.ToList();
            var users = _context.User.ToList();
            var bloodBank = _context.BloodBankLoactions.ToList();

            //Determine how is Request to recive donation via our portal 
            if (reqName != null && !(reqName.Equals("")))
            {
                users = users.Where(u => u.Name.Contains(reqName)).ToList();
            }
            if (qtn > 0)
            {
                boodUnitRequest = boodUnitRequest.Where(d => d.Qtn == qtn).ToList();
            }
            if (bloodTypeId != 0)
            {
                bloodType = bloodType.Where(b => b.BloodTypeId == bloodTypeId).ToList();
            }
            //Determine how is Request to recive donation via our portal 

            var innerJoin = from bu in boodUnitRequest
                            join
                            b in bloodType on bu.BloodTypeId equals b.BloodTypeId
                            join u in users on bu.UserId equals u.UserId

                            select new BloodUnitRequestDetails
                            {
                                User = u,
                                BloodType = b,
                                BloodUnitRequest = bu
                            };

            ViewBag.bloodType = _context.BloodType.ToList();
            return View("UnitBloodRequest",innerJoin);
        }

        public IActionResult Logout()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Admin")
            {
                HttpContext.Session.Remove("UserId");
                HttpContext.Session.Remove("Role");
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Home");
            }
            return RedirectToAction("Index", "Home");
        }

        public string GetSecureString(string input)
        {
            using (MD5 md5Hash = MD5.Create())
            {
                input = GetMd5Hash(md5Hash, GetMd5Hash(md5Hash, GetMd5Hash(md5Hash, GetMd5Hash(md5Hash, input))));
            }

            return EnryptString(input);
        }




        static string GetMd5Hash(MD5 md5Hash, string input)
        {
            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder sBuilder = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }
            return sBuilder.ToString();
        }

        static string DecryptString(string encrString)
        {
            byte[] b;
            string decrypted;
            try
            {
                b = Convert.FromBase64String(encrString);
                decrypted = System.Text.ASCIIEncoding.ASCII.GetString(b);
            }
            catch (FormatException fe)
            {
                decrypted = "";
                throw fe;
            }
            return decrypted;
        }

        static string EnryptString(string strEncrypted)
        {
            byte[] b = System.Text.ASCIIEncoding.ASCII.GetBytes(strEncrypted);
            string encrypted = Convert.ToBase64String(b);
            return encrypted;
        }
    }
}
