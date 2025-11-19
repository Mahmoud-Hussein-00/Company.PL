using AutoMapper;
using Company.BLL.Interfaces;
using Company.DAL.Models;
using Company.PL.DTOS;
using Company.PL.Healper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Company.PL.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        //private readonly IEmployeeRepository _EmployeeRepository;
        //private readonly IDepartmentRepositorie _DepartmantRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _Mapper;
        public EmployeeController(/*IEmployeeRepository EmployeeRepository,
                                  IDepartmentRepositorie departmentRepositorie,*/
                                  IUnitOfWork unitOfWork,
                                  IMapper mapper) //DI
        {
            //_EmployeeRepository = EmployeeRepository;
            //_DepartmantRepository = departmentRepositorie;
            _unitOfWork = unitOfWork;
            _Mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? SearchInput)
        {
            IEnumerable<Employee> employees;
            if (string.IsNullOrEmpty(SearchInput))
            {
                employees = await _unitOfWork.EmployeeRepository.GetAllAsync();
            }
            else
            {
                employees= await _unitOfWork.EmployeeRepository.GetByNameAsync(SearchInput);
            }
            //ViewBag.Message = "Hello 7ouda, Keep Doing"  ;
            //ViewData["Message"] = "Hallo Mahmoud, Keep Doing";
            return View(employees);
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var department = await _unitOfWork.DepartmentRepository.GetAllAsync();
            ViewData["departmants"] = department;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEmployeeDTO model)
        {
            if (ModelState.IsValid)
            {
                if (model.Image is not null)
                {
                    model.ImageName = DocumentSettings.UploadFile(model.Image, "Images");
                }
                //var employee = new Employee() //Manual Mapping(Casting)
                //{
                //    Name = model.Name,
                //    Age = model.Age,
                //    Email = model.Email,
                //    Address = model.Address,
                //    Phone = model.Phone,
                //    Salary = model.Salary,
                //    IActive = model.IActive,
                //    IsDeleted = model.IsDeleted,
                //    HiringDate = model.HiringDate,
                //    CreateAt = model.CreateAt,
                //    DepartmentId = model.DepartmentId,
                //};
                var employee = _Mapper.Map<Employee>(model);
                //var Count = _unitOfWork.EmployeeRepository.Add(employee);
                await _unitOfWork.EmployeeRepository.AddAsync(employee);
                var Count = await _unitOfWork.CompleteAsync();

                if (Count > 0)
                {
                    TempData["Message"] = "Employee Creatded";
                    return RedirectToAction("Index");
                }
            }
            return View(model);
        }

        [HttpGet]
       public async Task<IActionResult> Details(int? id , string ViewName = "Details")
        {
            if (id is null) return BadRequest(" Invalid Id!");

            var employee = await _unitOfWork.EmployeeRepository.GetAsync(id.Value);
            if (employee is null)
            {
                return NotFound(new { StatusCode = 404, Message = $"Employee with Id: {id} is not found." });
            }
            return View(ViewName,employee);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var department = await _unitOfWork.DepartmentRepository.GetAllAsync();
            ViewData["departmants"] = department;
            if (id is null) return BadRequest(" Invalid Id!");

            var employee = await _unitOfWork.EmployeeRepository.GetAsync(id.Value);
            if (employee is null)
            {
                return NotFound(new { StatusCode = 404, Message = $"Employee with Id: {id} is not found." });
            }
            //var EmployeeDto = new CreateEmployeeDTO()
            //{
            //    Name = employee.Name,
            //    Age = employee.Age,
            //    Email = employee.Email,
            //    Address = employee.Address,
            //    Phone = employee.Phone,
            //    Salary = employee.Salary,
            //    IActive = employee.IActive,
            //    IsDeleted = employee.IsDeleted,
            //    HiringDate = employee.HiringDate,
            //    CreateAt = employee.CreateAt,
            //    DepartmentId = employee.DepartmentId,
            //};
            var EmployeeDto = _Mapper.Map<CreateEmployeeDTO>(employee);
            return View(EmployeeDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id, CreateEmployeeDTO model)
        {
            if (ModelState.IsValid)
            {
                if(model.ImageName is not null && model.Image is not null)
                {
                    DocumentSettings.DeleteFile(model.ImageName, "Images");
                }
                if(model.Image is not null)
                {
                    model.ImageName = DocumentSettings.UploadFile(model.Image, "Images");
                }
                var employee = new Employee() 
                {
                    Id = id,
                    ImageName = model.ImageName,
                    Name = model.Name,
                    Age = model.Age,
                    Email = model.Email,
                    Address = model.Address,
                    Phone = model.Phone,
                    Salary = model.Salary,
                    IActive = model.IActive,
                    IsDeleted = model.IsDeleted,
                    HiringDate = model.HiringDate,
                    CreateAt = model.CreateAt,
                    DepartmentId = model.DepartmentId,
                };
                //var Count = _unitOfWork.EmployeeRepository.Update(employee);
                _unitOfWork.EmployeeRepository.Update(employee);
                var Count = await _unitOfWork.CompleteAsync();
                if (Count > 0)
                {
                    return RedirectToAction("Index");
                }
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {

            return await Details(id , "Delete");
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromRoute]int id , Employee employee)
        {
            if (ModelState.IsValid)
            {
                if(id != employee.Id) BadRequest();
                //int Count = _unitOfWork.EmployeeRepository.Delete(employee);
                _unitOfWork.EmployeeRepository.Delete(employee);
                var Count = await _unitOfWork.CompleteAsync();
                if(Count > 0)
                {             
                    if(employee.ImageName is not null)
                    {
                        DocumentSettings.DeleteFile(employee.ImageName, "Images");
                    }
                    return RedirectToAction("Index");
                }
            }
            return View(employee);
        }

    }
}
