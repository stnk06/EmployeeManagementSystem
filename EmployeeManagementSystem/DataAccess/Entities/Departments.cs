namespace EmployeeManagementSystem.DataAccess.Entities
{
    public class Department
    {
        public int DepartmentID { get; set; }
        public string Name { get; set; }
        public int? HeadEmployeeID { get; set; }       
        public string HeadName { get; set; }
    }
}