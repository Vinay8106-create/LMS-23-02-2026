CREATE TABLE LoanMasterDraft
(
	Id BIGINT IDENTITY(1,1) NOT NULL,
	LoanCode NVARCHAR(10) NOT NULL,
	EffectiveDate DATETIME NOT NULL,
	DraftStatusId INT NOT NULL,
	DraftStatusValue VARCHAR(5) NOT NULL,
	LoanMasterStatusId INT NOT NULL,
	LoanMasterStatusValue VARCHAR(5) NOT NULL,
	LoanTypeId INT NULL,
	LoanTypeValue VARCHAR(5) NULL,

	CONSTRAINT PK_LoanMasterDraft_Id PRIMARY KEY (Id)
)

CREATE TABLE LoanMasterDraftDetail
(
	Id BIGINT IDENTITY(1,1) NOT NULL,
	LoanMasterDraftId BIGINT NOT NULL,
	ApplicationTypeId INT NOT NULL,
	ApplicationTypeValue VARCHAR(5) NOT NULL,
	MinInterestRate DECIMAL(5, 2) NOT NULL,
	MaxInterestRate DECIMAL(5, 2) NOT NULL,
	FixedInterestRate DECIMAL(5, 2) NOT NULL,
	MinLoanAmount DECIMAL(20, 2) NOT NULL,
	MaxLoanAmount DECIMAL(20, 2) NOT NULL,
	FixedLoanAmount DECIMAL(20, 2) NOT NULL,
	MoratoriaumPeriodInYear INT NOT NULL,
	MoratoriaumPeriodInMonth INT NOT NULL,
	MoratoriaumPeriodInDays INT NOT NULL,
	InterestCalculationTypeId INT NOT NULL,
	InterestCalculationTypeValue VARCHAR(5) NOT NULL,
	ApplicationSubTypeId INT NULL,
	ApplicationSubTypeValue VARCHAR(5) NULL,
	IsHoldInterest CHAR(1) NULL,
	MemberTypeId INT NULL,
	MemberTypeValue VARCHAR(5) NULL,

	CONSTRAINT PK_LoanMasterDraftDetail_Id PRIMARY KEY (Id),
	CONSTRAINT FK_LoanMasterDraftDetail_LoanMasterDraft FOREIGN KEY (LoanMasterDraftId) REFERENCES LoanMasterDraft(Id)
)

CREATE TABLE LoanMasterFeeDraft
(
	Id BIGINT IDENTITY(1,1) NOT NULL,
	LoanMasterDraftId BIGINT NOT NULL,
	LoanApplicationTypeId INT NOT NULL,
	LoanApplicationTypeValue VARCHAR(5) NOT NULL,
	FeeCategoryId INT NOT NULL,
	FeeCategoryValue VARCHAR(5) NOT NULL,
	FrequencyTypeId INT NOT NULL,
	FrequencyTypeValue VARCHAR(5) NOT NULL,
	FeeAmount DECIMAL(5, 2) NOT NULL,
	FeePercentage DECIMAL(5, 2) NOT NULL,
	EffectiveDate DATETIME NULL,
	LoanApplicationSubTypeId INT NULL,
	LoanApplicationSubTypeValue VARCHAR(5) NULL,
	MemberTypeId INT NULL,
	MemberTypeValue VARCHAR(5) NULL,
	
	CONSTRAINT PK_LoanMasterFeeDraft_Id PRIMARY KEY (Id),
 	CONSTRAINT FK_LoanMasterFeeDraft_LoanMasterDraft FOREIGN KEY (LoanMasterDraftId) REFERENCES LoanMasterDraft(Id)
)

CREATE TABLE LoanMasterDocumentDraft
(
	Id BIGINT IDENTITY(1,1) NOT NULL,
	LoanMasterDraftId BIGINT NOT NULL,
	LoanApplicationTypeId INT NOT NULL,
	LoanApplicationTypeValue VARCHAR(5) NOT NULL,
	DocumentTypeId INT NOT NULL,
	DocumentTypeValue VARCHAR(5) NOT NULL,
	EffectiveDate DATETIME NOT NULL,
	IsMandatory VARCHAR(1) NOT NULL,
	StatusId INT NOT NULL,
	StatusValue VARCHAR(5) NOT NULL,
	LoanApplicationSubTypeId INT NULL,
	LoanApplicationSubTypeValue VARCHAR(5) NULL,
	MemberTypeId INT NULL,
	MemberTypeValue VARCHAR(5) NULL,

	CONSTRAINT PK_LoanDocumentDraft_Id PRIMARY KEY (Id),
 	CONSTRAINT FK_LoanDocumentDraft_LoanMasterDraft FOREIGN KEY (LoanMasterDraftId) REFERENCES LoanMasterDraft(Id)
)

CREATE TABLE LoanMasterCheckListDraft
(
	Id BIGINT IDENTITY(1,1) NOT NULL,
	LoanMasterDraftId BIGINT NOT NULL,
	LoanApplicationTypeId INT NOT NULL,
	LoanApplicationTypeValue VARCHAR(5) NOT NULL,
	CheckListId INT NOT NULL,
	CheckListValue VARCHAR(5) NOT NULL,
	IsMandatory VARCHAR(1) NOT NULL,
	EffectiveDate DATETIME NOT NULL,
	StatusId INT NOT NULL,
	StatusValue VARCHAR(5) NOT NULL,
	LoanApplicationSubTypeId INT NULL,
	LoanApplicationSubTypeValue VARCHAR(5) NULL,
	MemberTypeId INT NULL,
	MemberTypeValue VARCHAR(5) NULL,

	CONSTRAINT PK_LoanChecklistDraft_Id PRIMARY KEY (Id),
 	CONSTRAINT FK_LoanChecklistDraft_LoanMasterDraft FOREIGN KEY (LoanMasterDraftId) REFERENCES LoanMasterDraft(Id)	
)

CREATE TABLE LoanMasterDraftAssignedOfficer
(
	Id BIGINT IDENTITY(1,1) NOT NULL,
	LoanMasterDraftId BIGINT NOT NULL,
	AssignedToTheOfficer BIGINT NOT NULL,
	AssignedByTheOfficer VARCHAR(5) NOT NULL,
	StatusId INT NOT NULL,
	StatusValue VARCHAR(5) NOT NULL,
	AssignedDate DATETIME NOT NULL,
	BranchId INT NOT NULL,
	BranchValue VARCHAR(5) NOT NULL,

	CONSTRAINT PK_LoanMasterDraftAssignedOfficer_Id PRIMARY KEY (Id),
 	CONSTRAINT FK_LoanMasterDraftAssignedOfficer_LoanMasterDraft FOREIGN KEY (LoanMasterDraftId) REFERENCES LoanMasterDraft(Id)

)

CREATE TABLE LoanMasterDraftNotes
(
	Id BIGINT IDENTITY(1,1) NOT NULL,
 	LoanMasterDraftId BIGINT NOT NULL,
	Notes NVARCHAR(500) NOT NULL,
	EnteredBy NVARCHAR(50) NOT NULL,
	EnteredDate DATETIME NOT NULL,
	StatusId INT NOT NULL,
	StatusValue VARCHAR(5) NOT NULL,

	CONSTRAINT PK_LoanMasterDraftNotes_Id PRIMARY KEY (Id),
 	CONSTRAINT FK_LoanMasterDraftNotes_LoanMasterDraft FOREIGN KEY (LoanMasterDraftId) REFERENCES LoanMasterDraft(Id)
)

CREATE TABLE LoanMasterDraftStatusHistory
(
	Id BIGINT IDENTITY(1,1) NOT NULL,
 	LoanMasterDraftId BIGINT NOT NULL,
	StatusId INT NOT NULL,
	StatusValue VARCHAR(5) NULL,
	ChangedBy NVARCHAR(50) NULL,
	ChangedDate DATETIME NOT NULL,

	CONSTRAINT PK_LoanMasterDraftStatusHistory_Id PRIMARY KEY (Id),
 	CONSTRAINT FK_LoanMasterDraftStatusHistory_LoanMasterDraft FOREIGN KEY (LoanMasterDraftId) REFERENCES LoanMasterDraft(Id)
)