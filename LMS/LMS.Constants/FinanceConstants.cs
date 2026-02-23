namespace LMS.Constants
{
    public class FinanceConstants
    {
        public const string Group = "Group";

        #region Cash Counter
        public static class CashCounters
        {
            public static class CashCounterReferenceNumber
            {
                public const int Id = 1034;
                public const string Constant = "CCTRN";
                public const string MetadataName = "CashCounterReferenceNumber";
                public const string PrefixName = "PrefixAliceName";

            }
            public static class Status
            {
                public const int Id = 1049;
                public const string PendingSubmission = "PENSU";
                public const string PendingApproval = "PENAP";
                public const string PendingVerification = "PENVR";
                public const string Approved = "APPRD";
                public const string Cancelled = "CANED";
                public const string Rejected = "REJED";
                public const string Closed = "CLOSD";
            }

            public static class Day
            {
                public const int Id = 1051;

                public const string StartTime = "StartTime";
                public const string EndTime = "EndTime";
                public const string BreakStartTime = "BreakStartTime";
                public const string BreakEndTime = "BreakEndTime";
                public const string IsHoliday = "IsHoliday";
            }

            public static class CashCounterNote
            {
                public const string NotesDDL = "CashCounterNotesDDL";
            }

            public static class CashCounterGroups
            {
                public const string Group = "Group";
                public const string AssignedTo = "AssignedTo";
                public const string ReAssign = "ReAssign";
            }
        }
        #endregion

        #region Cash Counter Assigned Cashier and Timing
        /* public static class CashCounterAssignedCashier
        {
            public const int StatusId = 1050;
        }

        public static class CashCounterTiming
        {
            public const int DayId = 1051;
            public const string StartTime = "StartTime";
            public const string EndTime = "EndTime";
            public const string BreakStartTime = "BreakStartTime";
            public const string BreakEndTime = "BreakEndTime";
            public const string IsHoliday = "IsHoliday";
        } */

        public static class CashierGroup
        {
            public const int Id = 522;
            public const string CashierGrp = "CASHR";
            public const string CashierGrpMetadata = "GroupName";

        }
        #endregion

        #region Deposit Book
        public static class DepositBook
        {
            public static class DepositBookStatus
            {
                public const int Id = 513;
                public const string Created = "CREAT";
                public const string Open = "OPEN";
                public const string FullyReconciled = "FUREC";
                public const string PartlyReconciled = "PAREC";
                public const string Closed = "CLOSD";
                public const string InitialStatusDescription = "Pending Creation";
            }
            public class DepositBookSummary
            {
                public const int ReceiptModeId = 514;
                //public const int CurrencyId = 502;
                public static class Denomination
                {
                    public const int DenominationId = 515;
                }
            }
            public static class DepositBookReferenceNumber
            {
                public const int Id = 1034;
                public const string Constant = "DBRFN";
                public const string DepositBook = "DB";
                public const string MetadataName = "DepositBookReferenceNumber";
            }
        }
        #endregion

        #region Refund Request
        public static class RefundRequest
        {
            /* public class ConverionRate
            {
                public const int Id = 3011;
                public const string Conver_Rate_value = "CONRA";
                public const string Conver_Rate_Meta_data = "Conversion Rate";
            } */
            /* public class Ledger
            {
                public const string Payment = "PYMNT";
                public const string RefundPaid = "REFPD";
                public const string InwardRefundPaid = "INRFP";
                public const int TransactionTypeId = 263;
            } */

            public class RefundRequestStatus
            {
                public const int Refund_Request_Status_Id = 3007;
                public const string Pending_Submission = "PNDSB";
                public const string Pending_Verification = "PNDVC";
                public const string Pending_Approval = "PNDAP";
                public const string Approved = "APROV";
                public const string Rejected = "REJEC";
                public const string Payment_In_Progress = "PYIPR";
                public const string Payment_Completed = "PYCMP";
                public const string Cancelled = "CNCLD";
            }
            public class RefundRequestType
            {
                public const int Id = 3014;
                public const string InWards = "INWRD";
                public const string OutWards = "OTWRD";
            }
        }
        #endregion

        #region Refund Request Payment
        public static class RefundRequestPayment
        {
            public class RefundRequestPaymentStatus
            {
                public const int Refund_Request_Payment_Status_Id = 3008;
                public const string Pending_Payment = "PNDPY";
                public const string Partially_Paid = "PRPAI";
                public const string Fully_Paid = "FLPAD";
                public const string Refund_Request_Payment_Cancelled = "CNCLD";
            }
            public class RefundRequestPaymentMode
            {
                public const int Refund_Request_Payment_Mode_Id = 3009;
                public const string Bank_Transfer = "BNKTR";
                public const string Cheque = "CHQUE";
                public const string Cash = "PCASH";
            }
            public static class RefundRequestAccountType
            {
                public const int Refund_Request_Account_Type_Id = 3010;
                public const string Savings = "SAVIG";
                public const string Current = "CURNT";
            }
        }
        #endregion

        #region Credit Memo
        public static class CreditMemoConstant
        {
            public class Status
            {
                public const int Id = 521;
                public const string PendingVerification = "PENVR";
                public const string Approved = "APPRO";
                public const string Cancelled = "CANCL";
                public const string PendingApproval = "PENAP";
                public const string PartiallyPaid = "PRTPD";
                public const string FullyPaid = "FULPD";
                public const string AssignedToMetadata = "AssignedTo";
                public const string StatusFlow = "StatusFlowAuthorizedGroups";
            }

            public class StoredProcedure
            {
                public const string CalculateRemittanceAvailableAmount = "APP_FIN_CalculateRemittanceAvailableAmount";
            }
            public class Ledger
            {
                public const string SourceTypeValue = "CRDIT";
                public const string TransactionTypeValue = "CREDT";
                public const int EmployerAccountLedgerID = 15;
                public const int EmployerCreditLedgerId = 8;
            }
        }
        #endregion

        #region Remittance and Remittance Allocation
        public static class Remittance
        {
            public static class RemittanceCode
            {
                public const int Id = 528;
                public const string INPAY = "INPAY";
                public const string INAPA = "INAPA";
            }
            public static class RemittanceStatus
            {
                public const int Id = 529;
                public const string Created = "CREAT";
                public const string Cancelled = "CANCE";
                public const string Completed = "COMPL";
                public const string ReversalApproved = "REVAP";
                public const string ReversalInProgress = "REVIN";
                public const string Reversed = "RVSED";
                public const string PendingChangeApproval = "PNCAP";
                public const string MoveToSuspense = "MVTSU";
                public const string Refunded = "REFND";
                public const string CompleteFailed = "COMFA";
            }
            public class RemittanceAllocation
            {
                public const int Id = 530;
                public const string UnAllocated = "UNALC";
                public const string AllocationInProgress = "ALCIP";
                public const string PartiallyAllocated = "PARAL";
                public const string FullyAllocated = "FULAL";
            }
        }
        #endregion

        #region Remittance Allocation Constant
        public static class RemittanceAllocationConstant
        {
            public class Reference
            {
                public const int TOReferenceId = 3005;
                public const string CreditMemo = "CRDMO";
            }
        }
        #endregion

        #region Change Receipt
        public static class ChangeReceipt
        {
            public class Status
            {
                public const int Id = 3017;
                public const string PendingChange = "PNCHG";
                public const string PendingVerification = "PENVR";
                public const string PendingApproval = "PENAP";
                public const string Approved = "APPRD";
                public const string Rejected = "REJED";
                public const string Cancelled = "CANCE";
                public const string Metadata = "AssignedTo";
                public const string HasAccess = "StatusFlowAuthorizedGroups";
            }
        }
        #endregion

        public static class StoredProcedure
        {
            public const string ReferenceNumber = "GenerateApplicationRefNo";  // sp name
            public const string SpGetPendingAndCompletedRemittance = "SpGetPendingAndCompletedRemittance";
        }

        #region Receipt
        public static class Receipt
        {
            public const int ReceiptModeId = 514;
            public static class ReceiptReferenceNumber
            {
                public const int Id = 1034;
                public const string Constant = "RERFN";
                public const string DepositBook = "DB";
                public const string Receipt = "RECPT";
                public const string MetadataName = "DepositBookReferenceNumber";
            }
            public class Status
            {
                public const int Id = 525;
                public const string Created = "CREAT";
                public const string Cancelled = "CANCE";
                public const string CancelationInProgress = "CANIP";
                public const string Completed = "COMPE";
                public const string ReversalInProgress = "REVPR";
                public const string Reversed = "RESED";
                public const string ChangeInProgress = "CNGIN";
                public const string FileUploadInProgress = "FUINP";
                public const string FileUploadFailed = "FUFLD";
                public const string CompletedInProgress = "COMIP";
                public const string CompletedFailed = "COMFA";
                public const string ReversedApproved = "REVAP";
                public const string HasAccess = "StatusFlowAuthorizedGroups";
            }
            public class HasAccess
            {
                public const int Id = 3033;
                public const string HasRemittanceEditAccess = "HasRemittanceEditAccess";
                public const string HasReceiptCancelAccess = "HasReceiptCancelAccess";
            }
        }
        #endregion

        #region Receipt Detail
        public static class ReceiptDetail
        {
            public class Status
            {
                public const int Id = 3007;
                public const string Cleared = "CLRD";
                public const string Received = "RCVD";
                public const string Bounced = "BNCD";
            }
            public class ReceiptMode
            {
                public const int Id = 3004;
                public const string Cash = "CASH";
                public const string Cheque = "CHQ";
                public const string DirectDeposit = "DD";
                public const string Card = "CARD";
                public const string CreditMemo = "CRTMO";
            }
            public class CardType
            {
                public const int Id = 3006;
                public const string Credit = "CRDIT";
                public const string Debit = "DEBIT";
            }
        }
        #endregion

        #region Message Numbers 
        public static class MessageNo
        {
            public const int No_1013 = 1013;
            public const int No_1014 = 1014;
            public const int No_1015 = 1015;
            public const int No_1016 = 1016;
            public const int No_1017 = 1016;
            public const int No_1023 = 1023;
            public const int No_1024 = 1024;
            public const int No_1025 = 1025;
            public const int No_1026 = 1026;
            public const int No_1027 = 1027;
            public const int No_1028 = 1028;
            public const int No_1029 = 1029;
            public const int No_1030 = 1030;
        }
        #endregion

    }
}

