namespace PeopleHub.Models.Entities
{
    public class UpdateEmployeeDto
    {

        public required string Name { get; set; }

        public required int Age { get; set; }
        public required string City { get; set; }
        public required int Salary { get; set; }
    }
}
