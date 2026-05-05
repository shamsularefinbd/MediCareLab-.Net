using MediCareLab.Data;
using MediCareLab.Models;
using MediCareLab.Models.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Controllers
{

    
    public class PatientController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _he;
        public PatientController(ApplicationDbContext _context, IWebHostEnvironment _he)
        {
            this._context = _context;
            this._he = _he;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.Patients.Include(x => x.LabEntries).ThenInclude(y => y.Test).ToListAsync());
        }
        public IActionResult AddNewTest(int? id)
        {
            ViewBag.tests = new SelectList(_context.Tests, "TestId", "TestName", id?.ToString() ?? "");
            return PartialView("_addNewTest");
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Aggregation()
        {
            var emp = _context.Patients.ToList();
            var db = _context.Patients;
            ViewBag.count = db.Count();
            ViewBag.Age = db.Any() ? db.Average(e => e.Age) : 0;
            ViewBag.BookingDate = db.Any() ? (DateTime?)db.Min(e => e.BookingDate) : null;
            return View(emp);
        }

        [HttpPost]
        public async Task<IActionResult> Create(PatientVM patientVM, int[] testId)
        {
            if (patientVM == null)
                return PartialView("_error");

            if (ModelState.IsValid)
            {
                Patient patient = new Patient()
                {
                    PatientName = patientVM.PatientName,
                    DateOfBirth = patientVM.DateOfBirth,
                    Age = patientVM.Age,
                    Phone = patientVM.Phone,
                    MaritalStatus = patientVM.MaritalStatus,
                    Image = patientVM.Image ?? string.Empty
                };

                //For Image
                var file = patientVM.ImageFile;
                string webroot = _he.WebRootPath ?? _he.ContentRootPath;
                string folder = "Images";

                if (file != null)
                {
                    string ext = Path.GetExtension(file.FileName);
                    string imgFileName = Path.GetRandomFileName() + ext;
                    string fileSave = Path.Combine(webroot, folder, imgFileName);

                    using (var stream = new FileStream(fileSave, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                        patient.Image = "/" + folder + "/" + imgFileName;
                    }
                }

                //For Test
                testId ??= Array.Empty<int>();
                foreach (var item in testId)
                {
                    LabEntry labEntry = new LabEntry()
                    {
                        Patient = patient,
                        PatientId = patient.PatientId,
                        TestId = item
                    };
                    _context.LabEntries.Add(labEntry);
                }
                await _context.SaveChangesAsync();
                return PartialView("_success");
            }
            return PartialView("_error");
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return BadRequest();

            var patient = await _context.Patients.FirstOrDefaultAsync(x => x.PatientId == id.Value);
            if (patient == null)
                return NotFound();

            PatientVM patientVM = new PatientVM()
            {
                PatientId = patient.PatientId,
                PatientName = patient.PatientName,
                DateOfBirth = patient.DateOfBirth,
                Age = patient.Age,
                Phone = patient.Phone,
                Image = patient.Image,
                BookingDate =patient.BookingDate,
                MaritalStatus = patient.MaritalStatus,
                TestList = new List<int>()
            };
            //Test
            var existingTest = _context.LabEntries.Where(x => x.PatientId == id.Value).ToList();
            foreach (var item in existingTest)
            {
                patientVM.TestList.Add(item.TestId);
            }
            return View(patientVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PatientVM patientVM, int[] testId)
        {
            if (patientVM == null)
                return PartialView("_error");

            if (ModelState.IsValid)
            {
                Patient patient = new Patient()
                {
                    PatientId = patientVM.PatientId,
                    PatientName = patientVM.PatientName,
                    DateOfBirth = patientVM.DateOfBirth,
                    Age = patientVM.Age,
                    Phone = patientVM.Phone,
                    MaritalStatus = patientVM.MaritalStatus,
                    Image = patientVM.Image ?? string.Empty
                };

                //Image
                var file = patientVM.ImageFile;
                var oldPic = patientVM.Image;
                if (file != null)
                {
                    string webroot = _he.WebRootPath ?? _he.ContentRootPath;
                    string folder = "Images";
                    string ext = Path.GetExtension(file.FileName);
                    string imgFileName = Path.GetRandomFileName() + ext;
                    string fileSave = Path.Combine(webroot, folder, imgFileName);

                    using (var stream = new FileStream(fileSave, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                        patient.Image = "/" + folder + "/" + imgFileName;
                    }
                }
                else
                {
                    patient.Image = oldPic ?? string.Empty;
                }

                //Test
                var existTest = _context.LabEntries.Where(x => x.PatientId == patient.PatientId).ToList();
                foreach (var item in existTest)
                {
                    _context.LabEntries.Remove(item);
                }

                //add new Test
                testId ??= Array.Empty<int>();
                foreach (var item in testId)
                {
                    LabEntry labEntry = new LabEntry()
                    {
                        PatientId = patient.PatientId,
                        TestId = item
                    };
                    _context.LabEntries.Add(labEntry);
                }
                _context.Update(patient);
                await _context.SaveChangesAsync();
                return PartialView("_success");
            }
            return PartialView("_error");
        }

        //[Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return BadRequest();

            var patient = await _context.Patients.FirstOrDefaultAsync(x => x.PatientId == id.Value);
            if (patient == null)
                return NotFound();

            var existingTests = _context.LabEntries.Where(x => x.PatientId == id.Value).ToList();
            foreach (var item in existingTests)
            {
                _context.LabEntries.Remove(item);
            }
            _context.Remove(patient);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

