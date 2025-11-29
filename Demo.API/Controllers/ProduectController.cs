using Demo.BL.Helper;
using Demo.BL.Model;
using Demo.BL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Demo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProduectController : ControllerBase
    {
        private readonly IproduectServices produectServices;

        public ProduectController(IproduectServices _produectServices)
        {
            produectServices = _produectServices;
        }

        [HttpGet("~/GetAllProduects")]

        public async Task<IActionResult> Get()
        {
            try
            {
                var result = await produectServices.GetproduecAsync();
                var response = new ApiRespones<IEnumerable<produectDTO>> { Code = 200, Status = "Success", Result = result };
                return Ok(response);

            }
            catch (Exception ex)
            {
                var response = new ApiRespones<string> { Code = 500, Status = "internal server error", Result = ex.Message };
                return StatusCode(500, response);
            }

        }
        //====================
        [HttpGet("~/Getproduect/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var data = await produectServices.GetproduectByIdAsync(id);
                var response = new ApiRespones<produectDTO> { Code = 200, Status = "succes",Result=data };
                return Ok(response);
            }
            catch (Exception ex)
            {
                var response = new ApiRespones<string> { Code = 500, Status = "Error srever", Result = ex.Message };
                return Ok(response);
            }
        }

        //==================
        [HttpPost("~/createProduect")]

        public IActionResult Pos(produectDTO model)
        {
            try
            {
                produectServices.Createproduec(model);
                var response = new ApiRespones<string> { Code = 200, Status = "suecces", Result = "create produect" };
                return Ok(response);
            }
            catch (Exception ex)
            {

                var response = new ApiRespones<string> { Code = 500, Status = "errror server", Result=ex.Message };
                return StatusCode(500, response);
            }


        }
        //============
        [HttpPut("~/updateProduct")]
        public IActionResult Put(produectDTO model)
        {

            try
            {
                produectServices.updateproduect(model);
                var response = new ApiRespones<string> { Code = 200, Status = "succes", Result = "update produect" };
                return Ok(response);
            }
            catch (Exception ex)
            {
                var response = new ApiRespones<string> { Code = 500, Status = "Error serves", Result = ex.Message };
                return StatusCode(500,response);
            }
        }
        //===========
        [HttpDelete("~/deleteProduct")]

        public IActionResult Delet(produectDTO model)
        {
            try
            {
                produectServices.Deleteproduec(model);
                var response = new ApiRespones<string> { Code = 200, Status = "succes", Result = "delete produect" };
                return Ok(response);
            }
            catch (Exception ex)
            {
                var response = new ApiRespones<string> { Code = 500, Status = "Error server", Result = ex.Message };
                return StatusCode(500, response);
            }
        }



    }  }
