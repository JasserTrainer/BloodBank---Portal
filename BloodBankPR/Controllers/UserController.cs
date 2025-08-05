using BloodBankPR.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace BloodBankPR.Controllers
{
    public class UserController : Controller
    {
        public readonly BloodBankDbContext _context;

        public UserController(BloodBankDbContext context)
        {
            _context = context;
        }
        public IActionResult MainContent()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role")== "User")
            {
            var LatestDonationRequest = _context.DonationRequest.OrderByDescending(x => x.DonationRequestId).ToList();
            var BloodType = _context.BloodType.ToList();
            var usersInfo = _context.User.Where(x => x.UserTypeId == 3).ToList();
            var nearstBloodBank = _context.BloodBankLoactions.ToList();

            var innerJoin = from ldr in LatestDonationRequest
                            join bt in BloodType
                            on ldr.RequiredBloodTypeId equals bt.BloodTypeId
                            join u in usersInfo on ldr.UserId equals u.UserId
                            
                            select new DonationRequestJoinDTO
                            {
                                BloodUnitsRequests = ldr,
                                BloodType = bt,
                                User = u,
                                
                            };
            //int oNeg,oPlus,bNeg,bPlus,abNeg,abPlus,aPlus,aNeg;

            ViewBag.oNeg = _context.BloodUnits.Where(x => x.BloodTypeId == 1).First().Qtn;
            ViewBag.oPlus = _context.BloodUnits.Where(x => x.BloodTypeId == 2).First().Qtn;
            ViewBag.bNeg = _context.BloodUnits.Where(x => x.BloodTypeId == 3).First().Qtn;
            ViewBag.bPlus = _context.BloodUnits.Where(x => x.BloodTypeId == 4).First().Qtn;
            ViewBag.abNeg = _context.BloodUnits.Where(x => x.BloodTypeId == 5).First().Qtn;
            ViewBag.abPlus = _context.BloodUnits.Where(x => x.BloodTypeId == 6).First().Qtn;
            ViewBag.aPlus = _context.BloodUnits.Where(x => x.BloodTypeId == 7).First().Qtn;
            ViewBag.aNeg = _context.BloodUnits.Where(x => x.BloodTypeId == 8).First().Qtn;

            return View(innerJoin.Take(6));
            }
            return RedirectToAction("Index","Home");
        }

        public IActionResult WhoWeAre()
        {   if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "User")
            {
                return View();
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult DonationRequestMain()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "User")
            {
                var LatestDonationRequest = _context.DonationRequest.OrderByDescending(x => x.DonationRequestId).ToList();
                var BloodType = _context.BloodType.ToList();
                var usersInfo = _context.User.Where(x => x.UserTypeId == 3).ToList();
               

                var innerJoin = from ldr in LatestDonationRequest
                                join bt in BloodType
                                on ldr.RequiredBloodTypeId equals bt.BloodTypeId
                                join u in usersInfo on ldr.UserId equals u.UserId
                               
                                select new DonationRequestJoinDTO
                                {
                                    BloodUnitsRequests = ldr,
                                    BloodType = bt,
                                    User = u
                                   
                                };
                return View(innerJoin);
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "User")
            {
                ViewBag.units = _context.BloodUnits.Sum(x => x.Qtn);
            ViewBag.donation = _context.DonationRequest.Where(w=>w.UserId == HttpContext.Session.GetInt32("UserId")).Count();
            ViewBag.bloodRequest = _context.BloodUnitsRequests.Where(w => w.UserId == HttpContext.Session.GetInt32("UserId")).Count();
            ViewBag.dons = _context.Donation.Where(x => x.IsApproved == null
            || x.IsApproved == false).
            Count();


            ViewBag.donationInMonth = _context.DonationRequest.Where
                (x => x.DateTime > System.DateTime.Now.AddMonths(-1) && x.UserId == HttpContext.Session.GetInt32("UserId")).Count();
                  
            ViewBag.unitsInMonth = _context.BloodUnitsRequests.Where
               (x => x.DateTime > System.DateTime.Now.AddMonths(-1) && x.UserId == HttpContext.Session.GetInt32("UserId")).Count();
            return View();
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult DonationRequest()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "User")
            {
                //All Donation Request
                var donationRequest = _context.DonationRequest
                .Where(x => x.IsApproved == null && x.UserId== HttpContext.Session.GetInt32("UserId")).ToList();
            var bloodType = _context.BloodType.ToList();
            var users = _context.User.Where(x => x.UserId == HttpContext.Session.GetInt32("UserId")).ToList();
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
        public IActionResult Donations(int id)
        {

            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "User")
            {
                //All unit Blood Request
            var donationRequest = _context.DonationRequest.Where(x => x.DonationRequestId == id).ToList();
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

            var donation = _context.Donation.Where(d => d.DonationRequestId == id && d.IsApproved == true).ToList();

            ViewBag.donationList = from d in donation
                                   join u in users
                                   on d.UserId equals u.UserId
                                   select new DonationListDetails
                                   {
                                       User = u,
                                       Donation = d
                                   };


            if (innerJoin.Count() > 0)
                return View(innerJoin.ElementAt(0));
            else
                return NotFound();
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult UnitBloodRequest()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "User")
            {
                //All Donation Request
                var boodUnitRequest = _context.BloodUnitsRequests
                .Where(x => x.IsApproved == null && x.UserId== HttpContext.Session.GetInt32("UserId")).ToList();
            var bloodType = _context.BloodType.ToList();
            var users = _context.User.Where(c=>c.UserId== HttpContext.Session.GetInt32("UserId")).ToList();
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

        [HttpPost]
        public IActionResult FillteringDonationRequest(string reqName, int qtn, int bloodTypeId)
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Doctor")
            {
                var donationRequest = _context.DonationRequest.ToList();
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
                    donationRequest = donationRequest.Where(d => d.RequiredUnit == qtn).ToList();
                }
                if (bloodTypeId != 0)
                {
                    bloodType = bloodType.Where(b => b.BloodTypeId == bloodTypeId).ToList();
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
            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public IActionResult Profile()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "User")
            {
                var user = _context.User.Where(x => x.UserId == HttpContext.Session.GetInt32("UserId")).SingleOrDefault();
            if (user != null)
            {
                ViewData["Datum"] = user.BirthDate.Value.ToShortDateString();
                return View(user);
            }
            return NotFound();
            }
            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public IActionResult UpdateProfile(int id
            , string address, string phone)
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "User")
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
            return RedirectToAction("Index", "Home");
        }


        public IActionResult InsertBloodUnitRequest()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "User")
            {
                return View(_context.BloodType.ToList());
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult InsertBloodUnitRequest(int bloodTypeId,int qtn , 
            DateTime date)
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "User")
            {
                BloodUnitsRequests bloodUnitsRequests = new BloodUnitsRequests();
            bloodUnitsRequests.DateTime = date;
            bloodUnitsRequests.BloodTypeId = bloodTypeId;
            bloodUnitsRequests.DonationRequiredAt = date;
            bloodUnitsRequests.Qtn = qtn>0?qtn:1;
            bloodUnitsRequests.UserId = HttpContext.Session.GetInt32("UserId");

            _context.Add(bloodUnitsRequests);
            _context.SaveChanges();

            return RedirectToAction("UnitBloodRequest");
            }
            return RedirectToAction("Index", "Home");
        }

        public IActionResult InsertDonationRequest()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "User")
            {
                return View(_context.BloodType.ToList());
            }
            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public IActionResult InsertDonationRequest(string title,string desc,int qtn,
            int bloodtypeID,DateTime dateTimeSart , DateTime dateTimeEnd)
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "User")
            {
                DonationRequest donationRequest = new DonationRequest();
            donationRequest.Title = title;
            donationRequest.DateTime = dateTimeSart;
            donationRequest.Description = desc; 
            donationRequest.RequiredUnit=qtn>0?qtn:1;   
            donationRequest.RequiredBloodTypeId = bloodtypeID;
            donationRequest.DonationStartAt = dateTimeSart;
            donationRequest.DontationEndAt = dateTimeEnd;
            donationRequest.UserId = HttpContext.Session.GetInt32("UserId");

            _context.Add(donationRequest);
            _context.SaveChanges();
            return RedirectToAction("DonationRequest");
            }
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Donate(int id)
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "User")
            {
                var don = _context.DonationRequest.
                Where(d=>d.DonationRequestId==id).FirstOrDefault();
            if (don != null)
            {
                return View(don);
            }
            return RedirectToAction("DonationRequestMain");
            }
            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public IActionResult Donate(int id,int qtn,DateTime date)
        {

            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "User")
            {
                Donation donation = new Donation();
            donation.Date = date;
            donation.UnitProvided = qtn;    
            donation.DonationRequestId=id;
            donation.UserId= HttpContext.Session.GetInt32("UserId");

            _context.Add(donation);
            _context.SaveChanges();
               return RedirectToAction("DonationRequestMain");
            }
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "User")
            {
                HttpContext.Session.Remove("UserId");
            HttpContext.Session.Remove("Role");
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
            }
            return RedirectToAction("Index", "Home");
        }

    }
}
