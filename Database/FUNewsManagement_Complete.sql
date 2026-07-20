/*
================================================================================
  FUNewsManagement_Complete.sql
  Project PRN222 – University Newsroom & Approval Workflow System
  Database hoàn chỉnh: giữ lõi Assign 1/2 + mở rộng workflow duyệt bài
================================================================================
*/
USE [master];
GO

IF DB_ID(N'FUNewsManagement') IS NOT NULL
BEGIN
    ALTER DATABASE [FUNewsManagement] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [FUNewsManagement];
END
GO

CREATE DATABASE [FUNewsManagement];
GO

USE [FUNewsManagement];
GO

/* -------------------------------------------------------------------------- */
/* 1. SystemAccount                                                           */
/*    AccountRole: 1 = Staff (Author), 2 = Lecturer, 3 = Editor               */
/*    Admin account KHÔNG lưu trong DB (đọc từ appsettings.json)              */
/* -------------------------------------------------------------------------- */
CREATE TABLE dbo.SystemAccount
(
    AccountID       SMALLINT       NOT NULL IDENTITY(1,1),
    AccountName     NVARCHAR(100)  NOT NULL,
    AccountEmail    NVARCHAR(70)   NOT NULL,
    AccountRole     INT            NOT NULL,
    AccountPassword NVARCHAR(70)   NOT NULL,
    IsActive        BIT            NOT NULL CONSTRAINT DF_SystemAccount_IsActive DEFAULT (1),
    CreatedDate     DATETIME2(0)   NOT NULL CONSTRAINT DF_SystemAccount_CreatedDate DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_SystemAccount PRIMARY KEY (AccountID),
    CONSTRAINT UQ_SystemAccount_Email UNIQUE (AccountEmail),
    CONSTRAINT CK_SystemAccount_Role CHECK (AccountRole IN (1, 2, 3))
);
GO

/* -------------------------------------------------------------------------- */
/* 2. Category (cây danh mục qua ParentCategoryID)                            */
/* -------------------------------------------------------------------------- */
CREATE TABLE dbo.Category
(
    CategoryID          SMALLINT       NOT NULL IDENTITY(1,1),
    CategoryName        NVARCHAR(100)  NOT NULL,
    CategoryDesciption  NVARCHAR(250)  NOT NULL, -- giữ tên cột theo Assign gốc
    ParentCategoryID    SMALLINT       NULL,
    IsActive            BIT            NOT NULL CONSTRAINT DF_Category_IsActive DEFAULT (1),
    CONSTRAINT PK_Category PRIMARY KEY (CategoryID),
    CONSTRAINT FK_Category_Parent FOREIGN KEY (ParentCategoryID)
        REFERENCES dbo.Category (CategoryID)
);
GO

/* -------------------------------------------------------------------------- */
/* 3. Tag                                                                     */
/* -------------------------------------------------------------------------- */
CREATE TABLE dbo.Tag
(
    TagID   INT            NOT NULL IDENTITY(1,1),
    TagName NVARCHAR(50)   NOT NULL,
    Note    NVARCHAR(400)  NULL,
    CONSTRAINT PK_Tag PRIMARY KEY (TagID),
    CONSTRAINT UQ_Tag_TagName UNIQUE (TagName)
);
GO

/* -------------------------------------------------------------------------- */
/* 4. NewsArticle                                                             */
/*    NewsStatus: 1 = active/public-ready, 0 = inactive                       */
/*    WorkflowStatus:                                                         */
/*      0 = Draft, 1 = Pending, 2 = Approved, 3 = Rejected, 4 = Published     */
/* -------------------------------------------------------------------------- */
CREATE TABLE dbo.NewsArticle
(
    NewsArticleID    NVARCHAR(20)   NOT NULL,
    NewsTitle        NVARCHAR(400)  NULL,
    Headline         NVARCHAR(150)  NOT NULL,
    CreatedDate      DATETIME2(0)   NULL,
    NewsContent      NVARCHAR(4000) NULL,
    NewsSource       NVARCHAR(400)  NULL,
    CategoryID       SMALLINT       NULL,
    NewsStatus       BIT            NULL CONSTRAINT DF_NewsArticle_NewsStatus DEFAULT (0),
    WorkflowStatus   TINYINT        NOT NULL CONSTRAINT DF_NewsArticle_Workflow DEFAULT (0),
    RejectionReason  NVARCHAR(500)  NULL,
    CreatedByID      SMALLINT       NULL,
    UpdatedByID      SMALLINT       NULL,
    ModifiedDate     DATETIME2(0)   NULL,
    PublishedDate    DATETIME2(0)   NULL,
    CONSTRAINT PK_NewsArticle PRIMARY KEY (NewsArticleID),
    CONSTRAINT FK_NewsArticle_Category FOREIGN KEY (CategoryID)
        REFERENCES dbo.Category (CategoryID),
    CONSTRAINT FK_NewsArticle_CreatedBy FOREIGN KEY (CreatedByID)
        REFERENCES dbo.SystemAccount (AccountID),
    CONSTRAINT FK_NewsArticle_UpdatedBy FOREIGN KEY (UpdatedByID)
        REFERENCES dbo.SystemAccount (AccountID),
    CONSTRAINT CK_NewsArticle_Workflow CHECK (WorkflowStatus IN (0, 1, 2, 3, 4))
);
GO

CREATE INDEX IX_NewsArticle_CategoryID ON dbo.NewsArticle (CategoryID);
CREATE INDEX IX_NewsArticle_CreatedByID ON dbo.NewsArticle (CreatedByID);
CREATE INDEX IX_NewsArticle_WorkflowStatus ON dbo.NewsArticle (WorkflowStatus);
CREATE INDEX IX_NewsArticle_CreatedDate ON dbo.NewsArticle (CreatedDate);
GO

/* -------------------------------------------------------------------------- */
/* 5. NewsTag (N-N)                                                           */
/* -------------------------------------------------------------------------- */
CREATE TABLE dbo.NewsTag
(
    NewsArticleID NVARCHAR(20) NOT NULL,
    TagID         INT          NOT NULL,
    CONSTRAINT PK_NewsTag PRIMARY KEY (NewsArticleID, TagID),
    CONSTRAINT FK_NewsTag_NewsArticle FOREIGN KEY (NewsArticleID)
        REFERENCES dbo.NewsArticle (NewsArticleID) ON DELETE CASCADE,
    CONSTRAINT FK_NewsTag_Tag FOREIGN KEY (TagID)
        REFERENCES dbo.Tag (TagID)
);
GO

/* -------------------------------------------------------------------------- */
/* 6. ArticleApproval – lịch sử duyệt / từ chối / xuất bản                    */
/*    ActionType: 1=Submit, 2=Approve, 3=Reject, 4=Publish, 5=Unpublish       */
/* -------------------------------------------------------------------------- */
CREATE TABLE dbo.ArticleApproval
(
    ApprovalID     INT            NOT NULL IDENTITY(1,1),
    NewsArticleID  NVARCHAR(20)   NOT NULL,
    ActionType     TINYINT        NOT NULL,
    ActionByID     SMALLINT       NOT NULL,
    ActionDate     DATETIME2(0)   NOT NULL CONSTRAINT DF_ArticleApproval_ActionDate DEFAULT (SYSUTCDATETIME()),
    Comments       NVARCHAR(500)  NULL,
    FromStatus     TINYINT        NULL,
    ToStatus       TINYINT        NULL,
    CONSTRAINT PK_ArticleApproval PRIMARY KEY (ApprovalID),
    CONSTRAINT FK_ArticleApproval_News FOREIGN KEY (NewsArticleID)
        REFERENCES dbo.NewsArticle (NewsArticleID) ON DELETE CASCADE,
    CONSTRAINT FK_ArticleApproval_Account FOREIGN KEY (ActionByID)
        REFERENCES dbo.SystemAccount (AccountID),
    CONSTRAINT CK_ArticleApproval_Action CHECK (ActionType IN (1, 2, 3, 4, 5))
);
GO

CREATE INDEX IX_ArticleApproval_NewsArticleID ON dbo.ArticleApproval (NewsArticleID);
GO

/* -------------------------------------------------------------------------- */
/* 7. AuditLog (tùy chọn – hỗ trợ truy vết)                                   */
/* -------------------------------------------------------------------------- */
CREATE TABLE dbo.AuditLog
(
    LogID        BIGINT         NOT NULL IDENTITY(1,1),
    AccountID    SMALLINT       NULL,
    ActionName   NVARCHAR(100)  NOT NULL,
    EntityName   NVARCHAR(100)  NULL,
    EntityKey    NVARCHAR(50)   NULL,
    Details      NVARCHAR(1000) NULL,
    CreatedDate  DATETIME2(0)   NOT NULL CONSTRAINT DF_AuditLog_CreatedDate DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_AuditLog PRIMARY KEY (LogID),
    CONSTRAINT FK_AuditLog_Account FOREIGN KEY (AccountID)
        REFERENCES dbo.SystemAccount (AccountID)
);
GO

/* ========================================================================== */
/* SEED DATA                                                                  */
/* ========================================================================== */

SET IDENTITY_INSERT dbo.SystemAccount ON;
INSERT INTO dbo.SystemAccount (AccountID, AccountName, AccountEmail, AccountRole, AccountPassword, IsActive)
VALUES
    (1, N'Emma William',     N'emma.staff@funews.local',    1, N'@@abc123@@', 1), -- Staff
    (2, N'Olivia James',     N'olivia.staff@funews.local',  1, N'@@abc123@@', 1), -- Staff
    (3, N'Isabella David',   N'isabella.editor@funews.local', 3, N'@@abc123@@', 1), -- Editor
    (4, N'Michael Charlotte',N'michael.lecturer@funews.local', 2, N'@@abc123@@', 1), -- Lecturer
    (5, N'Steve Paris',      N'steve.lecturer@funews.local', 2, N'@@abc123@@', 1); -- Lecturer
SET IDENTITY_INSERT dbo.SystemAccount OFF;
GO

SET IDENTITY_INSERT dbo.Category ON;
INSERT INTO dbo.Category (CategoryID, CategoryName, CategoryDesciption, ParentCategoryID, IsActive)
VALUES
    (1, N'Academic news',        N'Research findings, faculty appointments and academic announcements.', NULL, 1),
    (2, N'Student Affairs',      N'Student activities, clubs, organizations and sports.', NULL, 1),
    (3, N'Campus Safety',        N'Incidents and safety measures on campus.', NULL, 1),
    (4, N'Alumni News',          N'Achievements and accomplishments of alumni.', NULL, 1),
    (5, N'Capstone Project News',N'Capstone and graduation project highlights.', NULL, 0),
    (6, N'Research',             N'Research and innovation under Academic news.', 1, 1),
    (7, N'Events',               N'Campus events under Student Affairs.', 2, 1);
SET IDENTITY_INSERT dbo.Category OFF;
GO

SET IDENTITY_INSERT dbo.Tag ON;
INSERT INTO dbo.Tag (TagID, TagName, Note)
VALUES
    (1, N'Education',     N'Education Note'),
    (2, N'Technology',    N'Technology Note'),
    (3, N'Research',      N'Research Note'),
    (4, N'Innovation',    N'Innovation Note'),
    (5, N'Campus Life',   N'Campus Life Note'),
    (6, N'Faculty',       N'Faculty Achievements'),
    (7, N'Alumni',        N'Alumni News'),
    (8, N'Events',        N'University Events'),
    (9, N'Resources',     N'Campus Resources');
SET IDENTITY_INSERT dbo.Tag OFF;
GO

-- Draft
INSERT INTO dbo.NewsArticle
(NewsArticleID, NewsTitle, Headline, CreatedDate, NewsContent, NewsSource, CategoryID, NewsStatus, WorkflowStatus, CreatedByID, UpdatedByID, ModifiedDate)
VALUES
(N'1', N'Draft: Welcome Week Plan', N'Welcome Week Plan (Draft)',
 SYSUTCDATETIME(), N'Internal draft for welcome week schedule.', N'Internal', 2, 0, 0, 1, 1, SYSUTCDATETIME());

-- Pending
INSERT INTO dbo.NewsArticle
(NewsArticleID, NewsTitle, Headline, CreatedDate, NewsContent, NewsSource, CategoryID, NewsStatus, WorkflowStatus, CreatedByID, UpdatedByID, ModifiedDate)
VALUES
(N'2', N'Pending: New Mentorship Program', N'Alumni Mentorship Program',
 SYSUTCDATETIME(), N'Proposal for mentorship program awaiting editor review.', N'Alumni Office', 4, 0, 1, 1, 1, SYSUTCDATETIME());

-- Approved
INSERT INTO dbo.NewsArticle
(NewsArticleID, NewsTitle, Headline, CreatedDate, NewsContent, NewsSource, CategoryID, NewsStatus, WorkflowStatus, CreatedByID, UpdatedByID, ModifiedDate)
VALUES
(N'3', N'Approved: AI Department Appointment', N'Renowned Scholar Appointed as Head of AI Department',
 SYSUTCDATETIME(), N'Appointment news approved and ready to publish.', N'HR', 1, 0, 2, 2, 3, SYSUTCDATETIME());

-- Rejected
INSERT INTO dbo.NewsArticle
(NewsArticleID, NewsTitle, Headline, CreatedDate, NewsContent, NewsSource, CategoryID, NewsStatus, WorkflowStatus, RejectionReason, CreatedByID, UpdatedByID, ModifiedDate)
VALUES
(N'4', N'Rejected: Incomplete Safety Notice', N'Campus Safety Notice',
 SYSUTCDATETIME(), N'Draft missing official source confirmation.', N'N/A', 3, 0, 3,
 N'Thiếu nguồn xác nhận chính thức từ phòng An ninh.', 2, 3, SYSUTCDATETIME());

-- Published
INSERT INTO dbo.NewsArticle
(NewsArticleID, NewsTitle, Headline, CreatedDate, NewsContent, NewsSource, CategoryID, NewsStatus, WorkflowStatus, CreatedByID, UpdatedByID, ModifiedDate, PublishedDate)
VALUES
(N'5', N'University FU Celebrates Alumni Success', N'University FU Celebrates Success of Alumni in Various Fields',
 DATEADD(DAY, -10, SYSUTCDATETIME()),
 N'University FU recently commemorated the achievements of its esteemed alumni who have excelled in a multitude of fields.',
 N'N/A', 4, 1, 4, 1, 3, DATEADD(DAY, -9, SYSUTCDATETIME()), DATEADD(DAY, -9, SYSUTCDATETIME()));

INSERT INTO dbo.NewsArticle
(NewsArticleID, NewsTitle, Headline, CreatedDate, NewsContent, NewsSource, CategoryID, NewsStatus, WorkflowStatus, CreatedByID, UpdatedByID, ModifiedDate, PublishedDate)
VALUES
(N'6', N'New Research Findings Shed Light on STEM', N'New Research Findings Shed Light on STEM',
 DATEADD(DAY, -5, SYSUTCDATETIME()),
 N'Groundbreaking research conducted by the Research Department of FU has unveiled significant findings in STEM.',
 N'Research Office', 6, 1, 4, 2, 3, DATEADD(DAY, -4, SYSUTCDATETIME()), DATEADD(DAY, -4, SYSUTCDATETIME()));
GO

INSERT INTO dbo.NewsTag (NewsArticleID, TagID) VALUES
(N'2', 5), (N'2', 7), (N'2', 8),
(N'3', 1), (N'3', 4), (N'3', 8),
(N'5', 5), (N'5', 7), (N'5', 9),
(N'6', 2), (N'6', 3), (N'6', 4), (N'6', 6);
GO

INSERT INTO dbo.ArticleApproval (NewsArticleID, ActionType, ActionByID, ActionDate, Comments, FromStatus, ToStatus)
VALUES
(N'2', 1, 1, SYSUTCDATETIME(), N'Submit for review', 0, 1),
(N'3', 1, 2, DATEADD(DAY, -2, SYSUTCDATETIME()), N'Submit for review', 0, 1),
(N'3', 2, 3, DATEADD(DAY, -1, SYSUTCDATETIME()), N'Content looks good', 1, 2),
(N'4', 1, 2, DATEADD(DAY, -3, SYSUTCDATETIME()), N'Submit for review', 0, 1),
(N'4', 3, 3, DATEADD(DAY, -2, SYSUTCDATETIME()), N'Thiếu nguồn xác nhận chính thức từ phòng An ninh.', 1, 3),
(N'5', 1, 1, DATEADD(DAY, -11, SYSUTCDATETIME()), N'Submit', 0, 1),
(N'5', 2, 3, DATEADD(DAY, -10, SYSUTCDATETIME()), N'Approved', 1, 2),
(N'5', 4, 3, DATEADD(DAY, -9, SYSUTCDATETIME()), N'Published', 2, 4),
(N'6', 1, 2, DATEADD(DAY, -6, SYSUTCDATETIME()), N'Submit', 0, 1),
(N'6', 2, 3, DATEADD(DAY, -5, SYSUTCDATETIME()), N'Approved', 1, 2),
(N'6', 4, 3, DATEADD(DAY, -4, SYSUTCDATETIME()), N'Published', 2, 4);
GO

INSERT INTO dbo.AuditLog (AccountID, ActionName, EntityName, EntityKey, Details)
VALUES
(1, N'LOGIN', N'SystemAccount', N'1', N'Staff login success'),
(3, N'APPROVE', N'NewsArticle', N'3', N'Editor approved article 3'),
(3, N'REJECT', N'NewsArticle', N'4', N'Editor rejected article 4'),
(3, N'PUBLISH', N'NewsArticle', N'5', N'Editor published article 5');
GO

PRINT N'FUNewsManagement database created successfully with seed data.';
GO
