namespace AplicacionCitas.Backend.DAL.Models
{
    public class Patient
    {
        public string Document { get; set; }

        public string FullName { get; set; }

        public DateTime Birth { get; set; }

        public int Age { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }
    }
}

// Modelos usaremos FluentAPI y DTOS usaremos Data Annotations