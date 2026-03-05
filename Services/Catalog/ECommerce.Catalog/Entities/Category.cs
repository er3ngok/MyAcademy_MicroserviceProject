using ECommerce.Catalog.Entities.Common;

namespace ECommerce.Catalog.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
