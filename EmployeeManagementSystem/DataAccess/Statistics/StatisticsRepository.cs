using System;
using System.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using EmployeeManagementSystem.DataAccess.Entities;
using System.Data.SqlClient;
using System.Linq;

namespace EmployeeManagementSystem.DataAccess.Statistics
{
    public class StatisticsRepository
    {
        private readonly DatabaseContext _dbContext;

        public StatisticsRepository()
        {
            _dbContext = new DatabaseContext();
        }

        private Employee MapEmployeeBirthday(SqlDataReader reader)
        {
            return new Employee
            {
                EmployeeID = reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                LastName = reader.GetString(reader.GetOrdinal("LastName")),
                BirthDate = reader.GetDateTime(reader.GetOrdinal("BirthDate")),
            };
        }

        public int GetTotalEmployees()
        {
            string query = "SELECT COUNT(EmployeeID) FROM Employees;";
            object result = _dbContext.ExecuteScalar(query, null);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public async Task<int> GetTotalEmployeesAsync()
        {
            string query = "SELECT COUNT(EmployeeID) FROM Employees;";
            object result = await _dbContext.ExecuteScalarAsync(query, null);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public int GetTotalDepartments()
        {
            string query = "SELECT COUNT(DepartmentID) FROM Departments;";
            object result = _dbContext.ExecuteScalar(query, null);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public async Task<int> GetTotalDepartmentsAsync()
        {
            string query = "SELECT COUNT(DepartmentID) FROM Departments;";
            object result = await _dbContext.ExecuteScalarAsync(query, null);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public double GetAverageTenureYears()
        {
            string query = "SELECT AVG(CAST(DATEDIFF(day, HireDate, GETDATE()) AS FLOAT) / 365.25) FROM Employees;";
            object result = _dbContext.ExecuteScalar(query, null);
            return result != DBNull.Value && result != null ? Convert.ToDouble(result) : 0;
        }

        public async Task<double> GetAverageTenureYearsAsync()
        {
            string query = "SELECT AVG(CAST(DATEDIFF(day, HireDate, GETDATE()) AS FLOAT) / 365.25) FROM Employees;";
            object result = await _dbContext.ExecuteScalarAsync(query, null);
            return result != DBNull.Value && result != null ? Convert.ToDouble(result) : 0;
        }

        public int GetEmployeesOnVacationNow()
        {
            string query = @"
                SELECT COUNT(DISTINCT EmployeeID) 
                FROM Vacations 
                WHERE GETDATE() BETWEEN StartDate AND EndDate;";
            object result = _dbContext.ExecuteScalar(query, null);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public async Task<int> GetEmployeesOnVacationNowAsync()
        {
            string query = @"
                SELECT COUNT(DISTINCT EmployeeID) 
                FROM Vacations 
                WHERE GETDATE() BETWEEN StartDate AND EndDate;";
            object result = await _dbContext.ExecuteScalarAsync(query, null);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public List<Employee> GetUpcomingBirthdays()
        {
            string query = @"
                SELECT TOP 10 EmployeeID, FirstName, LastName, BirthDate
                FROM Employees
                ORDER BY
                    CASE
                        WHEN DATEADD(year, DATEDIFF(year, BirthDate, GETDATE()), BirthDate) >= GETDATE() 
                        THEN DATEADD(year, DATEDIFF(year, BirthDate, GETDATE()), BirthDate)
                        ELSE DATEADD(year, DATEDIFF(year, BirthDate, GETDATE()) + 1, BirthDate)
                    END
                ASC";
            return _dbContext.ExecuteQuery(query, null, MapEmployeeBirthday);
        }

        public async Task<List<Employee>> GetUpcomingBirthdaysAsync()
        {
            string query = @"
                SELECT TOP 10 EmployeeID, FirstName, LastName, BirthDate
                FROM Employees
                ORDER BY
                    CASE
                        WHEN DATEADD(year, DATEDIFF(year, BirthDate, GETDATE()), BirthDate) >= GETdate() 
                        THEN DATEADD(year, DATEDIFF(year, BirthDate, GETDATE()), BirthDate)
                        ELSE DATEADD(year, DATEDIFF(year, BirthDate, GETDATE()) + 1, BirthDate)
                    END
                ASC";
            return await _dbContext.ExecuteQueryAsync(query, null, MapEmployeeBirthday);
        }

        public DataTable GetEmployeeCountByDepartment()
        {
            string query = @"
                SELECT 
                    d.Name AS DepartmentName, 
                    COUNT(e.EmployeeID) AS EmployeeCount
                FROM Employees e
                JOIN Departments d ON e.DepartmentID = d.DepartmentID
                GROUP BY d.Name
                ORDER BY EmployeeCount DESC;";
            return _dbContext.ExecuteQueryForDataTable(query, null);
        }

        public async Task<DataTable> GetEmployeeCountByDepartmentAsync()
        {
            string query = @"
                SELECT 
                    d.Name AS DepartmentName, 
                    COUNT(e.EmployeeID) AS EmployeeCount
                FROM Employees e
                JOIN Departments d ON e.DepartmentID = d.DepartmentID
                GROUP BY d.Name
                ORDER BY EmployeeCount DESC;";
            return await _dbContext.ExecuteQueryForDataTableAsync(query, null);
        }

        public DataTable GetHiresByYear()
        {
            string query = @"
                SELECT 
                    YEAR(HireDate) AS HireYear, 
                    COUNT(EmployeeID) AS EmployeeCount
                FROM Employees
                GROUP BY YEAR(HireDate)
                ORDER BY HireYear ASC;";
            return _dbContext.ExecuteQueryForDataTable(query, null);
        }

        public async Task<DataTable> GetHiresByYearAsync()
        {
            string query = @"
                SELECT 
                    YEAR(HireDate) AS HireYear, 
                    COUNT(EmployeeID) AS EmployeeCount
                FROM Employees
                GROUP BY YEAR(HireDate)
                ORDER BY HireYear ASC;";
            return await _dbContext.ExecuteQueryForDataTableAsync(query, null);
        }

        public DataTable GetEmployeeCountByAgeGroup()
        {
            string query = @"
                SELECT 
                    CASE
                        WHEN Age < 25 THEN 'До 25'
                        WHEN Age BETWEEN 25 AND 34 THEN '25-34'
                        WHEN Age BETWEEN 35 AND 44 THEN '35-44'
                        WHEN Age BETWEEN 45 AND 54 THEN '45-54'
                        ELSE '55+'
                    END AS AgeGroup,
                    COUNT(*) AS EmployeeCount
                FROM (
                    SELECT DATEDIFF(year, BirthDate, GETDATE()) AS Age
                    FROM Employees
                ) AS AgeData
                GROUP BY 
                    CASE
                        WHEN Age < 25 THEN 'До 25'
                        WHEN Age BETWEEN 25 AND 34 THEN '25-34'
                        WHEN Age BETWEEN 35 AND 44 THEN '35-44'
                        WHEN Age BETWEEN 45 AND 54 THEN '45-54'
                        ELSE '55+'
                    END
                ORDER BY AgeGroup;";
            return _dbContext.ExecuteQueryForDataTable(query, null);
        }

        public async Task<DataTable> GetEmployeeCountByAgeGroupAsync()
        {
            string query = @"
                SELECT 
                    CASE
                        WHEN Age < 25 THEN 'До 25'
                        WHEN Age BETWEEN 25 AND 34 THEN '25-34'
                        WHEN Age BETWEEN 35 AND 44 THEN '35-44'
                        WHEN Age BETWEEN 45 AND 54 THEN '45-54'
                        ELSE '55+'
                    END AS AgeGroup,
                    COUNT(*) AS EmployeeCount
                FROM (
                    SELECT DATEDIFF(year, BirthDate, GETDATE()) AS Age
                    FROM Employees
                ) AS AgeData
                GROUP BY 
                    CASE
                        WHEN Age < 25 THEN 'До 25'
                        WHEN Age BETWEEN 25 AND 34 THEN '25-34'
                        WHEN Age BETWEEN 35 AND 44 THEN '35-44'
                        WHEN Age BETWEEN 45 AND 54 THEN '45-54'
                        ELSE '55+'
                    END
                ORDER BY AgeGroup;";
            return await _dbContext.ExecuteQueryForDataTableAsync(query, null);
        }

        public DataTable GetAverageSalaryByDepartment()
        {
            string query = @"
                SELECT 
                    d.Name AS DepartmentName,
                    AVG(p.BaseSalary) AS AverageSalary
                FROM Employees e
                JOIN Departments d ON e.DepartmentID = d.DepartmentID
                JOIN Positions p ON e.PositionID = p.PositionID
                GROUP BY d.Name
                ORDER BY AverageSalary DESC;";
            return _dbContext.ExecuteQueryForDataTable(query, null);
        }

        public async Task<DataTable> GetAverageSalaryByDepartmentAsync()
        {
            string query = @"
                SELECT 
                    d.Name AS DepartmentName,
                    AVG(p.BaseSalary) AS AverageSalary
                FROM Employees e
                JOIN Departments d ON e.DepartmentID = d.DepartmentID
                JOIN Positions p ON e.PositionID = p.PositionID
                GROUP BY d.Name
                ORDER BY AverageSalary DESC;";
            return await _dbContext.ExecuteQueryForDataTableAsync(query, null);
        }

        public async Task<DataTable> GetDetailedEmployeeReportAsync()
        {
            string query = @"
                SELECT 
                    d.Name AS DepartmentName,
                    (e.LastName + ' ' + e.FirstName) AS FullName,
                    p.Title AS PositionTitle,
                    e.HireDate,
                    p.BaseSalary AS Salary
                FROM Employees e
                JOIN Departments d ON e.DepartmentID = d.DepartmentID
                JOIN Positions p ON e.PositionID = p.PositionID
                ORDER BY d.Name, e.LastName";

            return await _dbContext.ExecuteQueryForDataTableAsync(query, null);
        }
    }
}