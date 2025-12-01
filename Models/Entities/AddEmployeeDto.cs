namespace PeopleHub.Models.Entities
{
    public class AddEmployeeDto
    {
        public required string Name { get; set; }
        public required int Age { get; set; }
        public required string City { get; set; }
        public required int Salary { get; set; }
    }
}
