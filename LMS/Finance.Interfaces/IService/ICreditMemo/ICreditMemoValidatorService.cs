using Finance.Domain;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICreditMemoValidatorService
    {
        Task ValidateCreditMemoNotes(CreditMemoNotes creditMemoNotes);
        Task ValidateCreditMemo(CreditMemo creditMemo, CreditMemoHeaderInformationDto creditMemoHeaderInformationDto);
        Task ValidateCreditMemoAmount(CreditMemo creditMemo);
        Task ValidateCreditMemoAlreadyInProgress(CreditMemo creditMemo);
        Task ValidateCreditMemoMandatoryField(CreditMemo creditMemo);
        Task ValidateCreditMemostatus(CreditMemo creditMemo, CreditMemoNotes creditMemoNotes);
        Task ValidateIfCreditMemoStatusIsCancelled(long CreditMemoId);
    }
}
