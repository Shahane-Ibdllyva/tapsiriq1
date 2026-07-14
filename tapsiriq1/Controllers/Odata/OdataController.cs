using Application.Services;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Models.View;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using System.Linq;

namespace tapsiriq1.Controllers.Odata
{
    [Route("odata")]
    public class OdataController : BaseOdataController
    {
        private readonly IStudentService _studentService;
        private readonly IProductService _productService;

        public OdataController(IStudentService studentService, IProductService productService)
        {
            _studentService = studentService;
            _productService = productService;
        }

        // EDM modeldə builder.Action("GetStudentExamReports") olaraq təyin etdiyimiz üçün URL avtomatik /odata/GetStudentExamReports olur
        [HttpGet("GetStudentExamReports")]
        [EnableQuery]
        public IActionResult GetStudentExamReports()
        {
            IQueryable<StudentExamReport> query = _studentService.GetStudentExamReportsQueryable();
            return Ok(query);
        }

        [HttpGet("GetProductWithCategory")]
        [EnableQuery]
        public IActionResult GetProductWithCategory()
        {
            IQueryable<ProductWithCategoryView> query = _productService.GetProductWithCategoryQueryable();
            return Ok(query);
        }
    }
}