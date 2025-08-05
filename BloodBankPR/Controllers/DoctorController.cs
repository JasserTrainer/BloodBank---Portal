using Aspose.Email.Clients;
using BloodBankPR.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System;
using System.Linq;
using Aspose.Email;
using Aspose.Email.Clients.Smtp;

namespace BloodBankPR.Controllers
{
    public class DoctorController : Controller
    {
        public readonly BloodBankDbContext _context;
        public DoctorController(BloodBankDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            //dashboard and stastics in website
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Doctor")
            {
            ViewBag.units = _context.BloodUnits.Sum(x=>x.Qtn);
            ViewBag.donation = _context.DonationRequest.Count();
            ViewBag.bloodRequest = _context.BloodUnitsRequests.Count();
            ViewBag.dons = _context.Donation.Where(x => x.IsApproved == null
            || x.IsApproved == false).
            Count();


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
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Doctor")
            {
                //All Donation Request
                var donationRequest = _context.DonationRequest
                .Where(x=>x.IsApproved==null || x.IsApproved==true).ToList();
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
        public IActionResult UnitBlood()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Doctor")
            {
                //All Donation Request
                var boodUnitRequest = _context.BloodUnitsRequests
                .Where(x => x.IsApproved == null).ToList();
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
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Doctor")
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
        public IActionResult Profile()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Doctor")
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
            //update
            var user = _context.User.Where(x => x.UserId == id).SingleOrDefault();
            if (user != null)
            {
                user.Address = address;
                user.Phone = phone;
                _context.Update(user);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        public IActionResult ManageUnitBlood(int id , int actionId)
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Doctor")
            {
                var unitBloodRequest= _context.BloodUnitsRequests.Where
                (b=>b.BloodUnitsRequestsId==id).ToList();
            if(unitBloodRequest.Count > 0)
            {
                var bloodType = _context.BloodType.ToList();
                var users = _context.User.ToList();
                var bloodBank = _context.BloodBankLoactions.ToList();

                //Determine how is Request to recive donation via our portal 

                var innerJoin = from bu in unitBloodRequest
                                join
                                b in bloodType on bu.BloodTypeId equals b.BloodTypeId
                                join u in users on bu.UserId equals u.UserId

                                select new BloodUnitRequestDetails
                                {
                                    User = u,
                                    BloodType = b,
                                    BloodUnitRequest = bu
                                };
               
                if(actionId == 2)
                { //2 view and take action
                    ViewBag.enableEditing = "editable";
                    ViewBag.list=_context.BloodBankLoactions.ToList();
                    return View("ReviewUnitBloodRequest", innerJoin.ElementAt(0));
                }
                else if(actionId == 3)
                {
                    //3 reject
                    unitBloodRequest.ElementAt(0).IsApproved = false;
                    unitBloodRequest.ElementAt(0).ApprovedAt = System.DateTime.Now;
                    unitBloodRequest.ElementAt(0).TheNereastBloodBankId = null;
                    unitBloodRequest.ElementAt(0).DoctorNote = "Reject by Doctor ";
                    _context.Update(unitBloodRequest.ElementAt(0));
                    _context.SaveChanges();
                }
                else
                {
                    return NotFound();
                }
                
            }
            return RedirectToAction("DonationRequest");
            }
            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public IActionResult AcceptUnitBloodRequest(int id, int nearestBloodBankId,string notes)
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Doctor")
            {
                var unitBloodRequest = _context.BloodUnitsRequests.Where
                (b => b.BloodUnitsRequestsId == id).FirstOrDefault();
            if (unitBloodRequest != null)
            {
                unitBloodRequest.IsApproved = true;
                unitBloodRequest.ApprovedAt = System.DateTime.Now;
                unitBloodRequest.TheNereastBloodBankId = nearestBloodBankId==0?1: nearestBloodBankId;
                unitBloodRequest.DoctorNote = notes;
                    SendOtpViaEmail("Your Unit Blood Request  Has been Accepted Go to "+_context.BloodBankLoactions.Where(x=>x.BloodBankLoactionsId== nearestBloodBankId).First().Name+"And Recive The Required Unit",
                   _context.User.Where(x => x.UserId == unitBloodRequest.UserId).First().Email, "Donation Request Accepted");
                    _context.Update(unitBloodRequest);
                _context.SaveChanges();
                
               
            }
            return RedirectToAction("UnitBlood");
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult ManageDonationRequest(int donid, int actionId)
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Doctor")
            {
                var requests = _context.DonationRequest.Where
                (d => d.DonationRequestId == donid).FirstOrDefault();
            if (requests != null)
            {
                if (actionId == 1)
                {
                    //1 Accept 
                    requests.IsApproved = true;
                    requests.DateTime = System.DateTime.Now;
                    _context.Update(requests);
                    _context.SaveChanges();
                        SendOtpViaEmail("Your Donation Request  Has been Accepted",
    _context.User.Where(x => x.UserId == requests.UserId).First().Email, "Donation Request Accepted");
                        return RedirectToAction("DonationRequest");
                    }
                else if (actionId == 2)
                {
                    //3 reject
                    requests.IsApproved = false;
                    requests.DateTime = System.DateTime.Now;
                    requests.DonationStartAt = System.DateTime.Now;
                    requests.DontationEndAt = System.DateTime.Now;
                    _context.Update(requests);
                    _context.SaveChanges();
                        return RedirectToAction("DonationRequest");
                    }
                else
                {
                    return NotFound();
                }

            }
            return RedirectToAction("DonationRequest");
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult ManageUserDonation(int donationid,int flagId)
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Doctor")
            {
                var donation = _context.Donation.Where(don=>don.DonationId == donationid)
                .FirstOrDefault();
            if (donation != null)
            {
                var requests = _context.DonationRequest.Where
                (d => d.DonationRequestId == donation.DonationRequestId).FirstOrDefault();
                if (requests != null)
                {
                    if (flagId == 1)
                    {
                        donation.ApprovedBy = HttpContext.Session.GetInt32("UserId");
                        donation.IsApproved = true;
                        _context.Update(donation);
                        requests.RequiredUnit -= donation.UnitProvided;
                        _context.Update(requests);
                        _context.SaveChanges();
                            SendOtpViaEmail("Your Donation  Has been Accepted",
                                _context.User.Where(x => x.UserId == donation.UserId).First().Email, "Donation Accepted");
                         return RedirectToAction("DonationRequest", "Doctor");

                        }
                    else if (flagId == 2)
                    {
                        donation.ApprovedBy = HttpContext.Session.GetInt32("UserId");
                        donation.IsApproved = false;
                        _context.Update(donation);
                        _context.SaveChanges();
                         return RedirectToAction("DonationRequest", "Doctor");
                        }
                    else
                    {
                        return NotFound();
                    }
                }
                
            }
            return NotFound();
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult AvailableUnits()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Doctor")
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
        public IActionResult FillteringUnitBloodRequest(string reqName, int qtn, int bloodTypeId)
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Doctor")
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
            return View("UnitBloodRequest", innerJoin);
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult Logout()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Doctor")
            {
                HttpContext.Session.Remove("UserId");
                HttpContext.Session.Remove("Role");
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Home");
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult ReviewUnitBloodRequest()
        {
            if (HttpContext.Session.GetInt32("UserId") != null && HttpContext.Session.GetString("Role") == "Doctor")
            {
                var unitBloodRequest = _context.BloodUnitsRequests.Where
               (b => b.BloodUnitsRequestsId == 1).FirstOrDefault();
            if (unitBloodRequest != null)
            {
                return View(unitBloodRequest);
            }

            return NotFound();
            }
            return RedirectToAction("Index", "Home");
        }

        [NonAction]
        void SendOtpViaEmail(string mess, string email,string subject)
        {
            // Create a new instance of MailMessage class
            MailMessage message = new MailMessage();

            // Set subject of the message, body and sender information
            message.Subject = subject;
            message.Body = mess;
            message.From = new MailAddress("Pcoding3@outlook.com", "BloodBank", false);
            // Add To recipients and CC recipients
            message.To.Add(new MailAddress(email, "Recipient 1", false));

            // Create an instance of SmtpClient class
            SmtpClient client = new SmtpClient();

            // Specify your mailing Host, Username, Password, Port # and Security option
            client.Host = "smtp.office365.com";
            client.Username = "Pcoding3@outlook.com";
            client.Password = "152Bisho@2023";
            client.Port = 587;
            client.SecurityOptions = SecurityOptions.SSLExplicit;
            try
            {
                // Send this email
                client.Send(message);
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.ToString());
            }


        }
    }
}
