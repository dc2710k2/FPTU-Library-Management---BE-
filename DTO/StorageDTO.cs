using System;

namespace CRUD.DTO
{
    public class StorageDTO
    {
        public int StorageId { get; set; }
        public int? LibraryId { get; set; }
        public string? StorageCode { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }
        public string? LibraryName { get; set; } // Thêm thuộc tính tên thư viện
    }
}
