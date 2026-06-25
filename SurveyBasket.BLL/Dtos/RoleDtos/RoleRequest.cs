namespace SurveyBasket.BLL.Dtos.RoleDtos ;

    public record RoleRequest
    (
        string Name,
        IList<string> Permissions
    );
