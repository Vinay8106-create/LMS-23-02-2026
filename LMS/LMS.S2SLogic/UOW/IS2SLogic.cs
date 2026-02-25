
namespace LMS.S2SLogic
{
    public interface IS2SLogic
    {
        AdminS2SLogic Admin { get; }
        CustomerS2SLogic Customer { get; }
        OrganizationS2SLogic Organization { get; }
    }
}