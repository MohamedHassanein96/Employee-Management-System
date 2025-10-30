namespace Employee_Management_System.Mapping
{
    public class MappingConfigurations : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Employee, EmployeeResponse>()
                .Map(dest => dest.JoiningDate, src => DateOnly.FromDateTime(src.JoiningDate));


            config.NewConfig<UpdateEmployeeRequest, Employee>().IgnoreNullValues(true);



            config.NewConfig<RegisterEmployeeRequest, ApplicationUser>()
            .Map(dest => dest.UserName, src => $"{src.FirstName}{src.LastName}");

        }
    }
}
