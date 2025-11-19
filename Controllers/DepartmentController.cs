using AutoMapper;
using Company.BLL.Interfaces;
using Company.BLL.Repositories;
using Company.DAL.Models;
using Company.PL.DTOS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Company.PL.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        //private readonly IDepartmentRepositorie _departmetRepositorie; //Null
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public DepartmentController(//IDepartmentRepositorie departmetRepositorie,
                                     IUnitOfWork unitOfWork,
                                     IMapper mapper)
        {
            //_departmetRepositorie = departmetRepositorie; //Depenency Injection
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string SearchInput)
        {
            IEnumerable<Department> department;
            if (string.IsNullOrEmpty(SearchInput)){
                department = await _unitOfWork.DepartmentRepository.GetAllAsync();
            }
            else
            {
                department= await _unitOfWork.DepartmentRepository.SearchByNameAsync(SearchInput);
            }

                return View(department);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost] // Send To DB
        public async Task<IActionResult> Create(CreateDepartmentDTO model)
        {
            if(ModelState.IsValid)
            {
                //var Department = new Department() //Manual Mapping
                //{
                //    Code = model.Code,
                //    Name = model.Name,
                //    CreateAt = model.CreateAt
                //};
                var Department = _mapper.Map<Department>(model);
                //var Count = _unitOfWork.DepartmentRepository.Add(Department);
                await _unitOfWork.DepartmentRepository.AddAsync(Department);
                var Count = await _unitOfWork.CompleteAsync();
                if (Count > 0)
                {
                    TempData["Message"] = "Department Created";
                    return RedirectToAction("Index");
                }
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id , string ViewName = "Details")
        {
            if (id is null) return BadRequest("Invalid Id");
            var department = await _unitOfWork.DepartmentRepository.GetAsync (id.Value);
            if (department is null)
                return NotFound(new { StatusCode = 404, Message = $"Department with Id: {id} is not found." });
            
            return View(ViewName, department);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {

            if (id is null) return BadRequest("Invalid Id");
            var department = await _unitOfWork.DepartmentRepository.GetAsync(id.Value);
            if (department is null)
                return NotFound(new { StatusCode = 404, Message = $"Department with Id: {id} is not found." });
            //var DepartmentDto = new CreateDepartmentDTO()
            //{
            //    Name = department.Name,
            //    Code = department.Code,
            //    CreateAt = department.CreateAt,
            //};
            var DepartmentDto = _mapper.Map<CreateDepartmentDTO>(department);
            return View(DepartmentDto);
            //return Details(id, "Edit");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id,CreateDepartmentDTO department)
        {
            if (ModelState.IsValid)
            {
                    var Department = new Department()
                    {
                        Id = id,
                        Code = department.Code,
                        Name = department.Name,
                        CreateAt = department.CreateAt
                    };
                //var Count = _unitOfWork.DepartmentRepository.Update(Department);
                _unitOfWork.DepartmentRepository.Update(Department);
                var Count = await _unitOfWork.CompleteAsync();
                if (Count > 0)
                    {
                        return RedirectToAction("Index");
                    }
                }

            return View(department);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            //if (id is null) return BadRequest("Invalid Id");
            //var department = _departmetRepositorie.Get(id.Value);
            //if (department is null)
            //    return NotFound(new { StatusCode = 404, Message = $"Department with Id: {id} is not found." });
            
            return await Details(id, "Delete");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromRoute]int id, [Bind("Id,Name,Code,CreateAt")]Department department)
        {
            if (ModelState.IsValid)
            {
                if (id != department.Id) BadRequest();
                //int Count = _unitOfWork.DepartmentRepository.Delete(department);
                _unitOfWork.DepartmentRepository.Delete(department);
                var Count = await _unitOfWork.CompleteAsync();
                if (Count > 0)
                {
                    return RedirectToAction("Index");
                }
            }
            return View(department);
        }

    }
}
