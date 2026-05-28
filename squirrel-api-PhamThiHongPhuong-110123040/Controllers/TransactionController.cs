using Microsoft.AspNetCore.Mvc;

namespace SquirrelAPI.Controllers
{
    public class GiaoDich
    {
        public int Id { get; set; }
        public string SoTaiKhoan { get; set; } = "";
        public double SoTien { get; set; }
        public string LoaiGiaoDich { get; set; } = "";
    }

    [ApiController]
    [Route("api/giaodich")]
    public class TransactionController : ControllerBase
    {
        private static readonly List<GiaoDich> dsGiaoDich = new List<GiaoDich>
        {
            new GiaoDich
            {
                Id = 1,
                SoTaiKhoan = "1023456789",
                SoTien = 500000,
                LoaiGiaoDich = "Nap tien"
            },
            new GiaoDich
            {
                Id = 2,
                SoTaiKhoan = "1023456789",
                SoTien = 200000,
                LoaiGiaoDich = "Rut tien"
            },
            new GiaoDich
            {
                Id = 3,
                SoTaiKhoan = "1098765432",
                SoTien = 100000,
                LoaiGiaoDich = "Nap tien"
            },
            new GiaoDich
            {
                Id = 4,
                SoTaiKhoan = "1098765432",
                SoTien = 150000,
                LoaiGiaoDich = "Rut tien"
            },
            new GiaoDich
            {
                Id = 5,
                SoTaiKhoan = "1055566677",
                SoTien = 300000,
                LoaiGiaoDich = "Nap tien"
            }
        };

        [HttpGet]
        public IActionResult GetGiaoDich()
        {
            return Ok(dsGiaoDich);
        }
    }
}