namespace MiniSupermarket.API.Models
{
    public class Category
    {
        //mã định danh nhóm hàng 
        public int CategoryId { get; set; }

        //tên nhóm hàng 
        public string CategoryName { get; set; } = string.Empty;

        //mô tả nhóm hàng 
        public string? Description { get; set; }
    }
}
