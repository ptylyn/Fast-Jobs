using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Jobs.Models;
using PagedList;
using PagedList.Mvc;
using System.IO;


namespace Jobs.Controllers
{
    public class JobsController : Controller
    {
        dbFastJobsDataContext data = new dbFastJobsDataContext();
        

        private List<Company> GetCompanies(int count)
        {
            return data.Companies.OrderByDescending(c => c.Employees).Take(count).ToList();
        }

        // GET: Jobs
        public ActionResult Index()
        {    
            return View();
        }
        [HttpGet]
        public ActionResult Search(String searchKey)
        {
            var jobs = from Job in data.Jobs
                         join Company in data.Companies on Job.CompanyID equals Company.ID
                         join JobCategory in data.JobCategories on Job.CategoryID equals JobCategory.ID
                         select new ListJobUser
                         {
                             id = Job.ID,
                             avatar = Company.Avatar,
                             name = Company.Name,
                             nameJob = Job.Name,
                             location = Job.WorkLocation,
                             salaryMin = Job.SalaryMin,
                             salaryMaX = Job.SalaryMax,
                             typeJob = JobCategory.TypeJob,
                         };
            if (!string.IsNullOrEmpty(searchKey))
            {
                jobs = jobs.Where(j => j.nameJob.Contains(searchKey));
            }
            return View(jobs);
        }

        public ActionResult Company()
        {
            // Lấy 5 cty nhiều nv nhất
            var listCompanies = GetCompanies(5);
            return PartialView(listCompanies);
        }

        public ActionResult JobsUser(int? page)
        {
            int iPageNum = (page ?? 1);
            int iPageSize = 3;
            var result = from Job in data.Jobs
                         join Company in data.Companies on Job.CompanyID equals Company.ID
                         join JobCategory in data.JobCategories on Job.CategoryID equals JobCategory.ID
                         select new ListJobUser
                         {
                             id = Job.ID,
                             avatar = Company.Avatar,
                             name = Company.Name,
                             nameJob = Job.Name,
                             location = Job.WorkLocation,
                             salaryMin = Job.SalaryMin,
                             salaryMaX = Job.SalaryMax,
                             typeJob = JobCategory.TypeJob,
                             
                         };
            return PartialView(result.ToPagedList(iPageNum, iPageSize));
        }

        public ActionResult LoginLogoutPartial()
        {
            return PartialView();
            //return Redirect(url);
        }

        public ActionResult NavPartial()
        {
            return PartialView();
        }

        public ActionResult FooterPartial()
        {
            return PartialView();
        }

        public ActionResult SliderPartial()
        {
            return PartialView();
        }
    }

    
}