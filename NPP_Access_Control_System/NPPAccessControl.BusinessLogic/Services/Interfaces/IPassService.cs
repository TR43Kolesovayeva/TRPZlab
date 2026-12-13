using NPPAccessControl.BusinessLogic.DTO;
 
namespace NPPAccessControl.BusinessLogic.Services.Interfaces;
 
public interface IPassService
{
    PassDTO CreatePass(CreatePassDTO request);
}
