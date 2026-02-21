using System.ComponentModel.DataAnnotations;
using Notify.Domain.Enums;

namespace Notify.Web.Models
{
    public class ReminderViewModel
    {
        [Required(ErrorMessage = "Please enter a title for your reminder")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 100 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please provide a reason or description")]
        [StringLength(500, ErrorMessage = "Reason cannot exceed 500 characters")]
        public string Reason { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a start date and time")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Starts At")]
        public DateTime StartTime { get; set; } = DateTime.Now.AddMinutes(5);

        [Required(ErrorMessage = "Please select a frequency")]
        public ReminderFrequency Frequency { get; set; }

        public List<ChannelSelectionViewModel> Channels { get; set; } = new List<ChannelSelectionViewModel>();
    }

    public class ChannelSelectionViewModel
    {
        public ChannelType Type { get; set; }
        public bool IsSelected { get; set; }
        public string DisplayName { get; set; } = string.Empty;
    }
}
