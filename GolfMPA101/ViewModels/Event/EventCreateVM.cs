using GolfMPA101.Models;

namespace GolfMPA101.ViewModels.Event
{
    public class EventCreateVM
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public IFormFile Image { get; set; }
    }
}
