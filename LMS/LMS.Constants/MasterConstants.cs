namespace LMS.Constants
{
    public class MasterConstants
    {
        public static class AttachmentPath
        {
            public const int AttachmentPathId = 20;
            public const string AttachmentFolder = "ATFOL";
            public const string AttachmentFolderMetadataName = "AttachmentFolder";
        }

        public static class Address
        {
            public const int ProvinceId = 1026;
            public const string Shefa = "PROV1";
            public const string Malampa = "PROV2";
            public const string Penama = "PROV3";
            public const string Sanma = "PROV4";

            public const int IsLandId = 1027;
            public const string Maewo = "ISLA1";
            public const string Pele = "ISLA2";
            public const string Emau = "ISLA3";
            public const string Merelava = "ISLA4";

            public const int VillageId = 1028;
            public const string Ipikil = "VILA1";
            public const string Longana = "VILA2";
            public const string Butmas = "VILA3";
            public const string Isangel = "VILA4";

            public const int LocationId = 1029;
            public const string Maskelynes = "LOCA1";
            public const string Norsup = "LOCA2";
            public const string Rano = "LOCA3";
            public const string Tomman = "LOCA4";

            public const int AreaId = 1030;
            public const int CountryId = 1031;
            public const string Fiji = "FIJI1";
        }

        public static class Customer
        {
            public const int MaritalStatusId = 1017;
        }

        public static class CustomerBankDetail
        {
            public const int AccountTypeId = 1018;
        }

        public static class CustomerReferenceNumber
        {
            public const int Id = 1034;
            public const string Constant = "CUSRN";
            public const string MetadataName = "CustomerReferenceNumber";
            public const string GenerateApplicationRefNo = "GenerateApplicationRefNo";
            public const string Prefix = "PrefixAliceName";
        }

        public static class Vendor
        {
            public const int VendorTypeId = 523;
            public const int VendorSubTypeId = 524;
        }

        public static class VendorBankDetail
        {
            public const int AccountTypeId = 1052;
        }

        public static class VendorContact
        {
            public const int DesignationId = 1033;
        }

        public static class VendorReferenceNumber
        {
            public const int Id = 1034;
            public const string Constant = "VENRN";
            public const string MetadataName = "VendorReferenceNumber";
            public const string GenerateApplicationRefNo = "GenerateApplicationRefNo";
            public const string Prefix = "PrefixAliceName";
        }

    }
}
