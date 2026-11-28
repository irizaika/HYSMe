namespace WebApp.Models
{

    public class PetDetailsViewModel
    {
        public PetViewModel Pet { get; set; } = new();

        public bool IsAuthenticated { get; set; } // can message owner
    }
}