--
-- PostgreSQL database dump
--

\restrict Wj3SIiHePhmIspLiGf2BPPOZkk62x2w4qKMnYsLRUMAudFoilZE6ceTEI5AD4j8

-- Dumped from database version 16.14 (Ubuntu 16.14-0ubuntu0.24.04.1)
-- Dumped by pg_dump version 16.14 (Ubuntu 16.14-0ubuntu0.24.04.1)

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

ALTER TABLE IF EXISTS ONLY public.user_tokens DROP CONSTRAINT IF EXISTS "FK_user_tokens_users_UserId";
ALTER TABLE IF EXISTS ONLY public.user_roles DROP CONSTRAINT IF EXISTS "FK_user_roles_users_UserId";
ALTER TABLE IF EXISTS ONLY public.user_roles DROP CONSTRAINT IF EXISTS "FK_user_roles_roles_RoleId";
ALTER TABLE IF EXISTS ONLY public.user_logins DROP CONSTRAINT IF EXISTS "FK_user_logins_users_UserId";
ALTER TABLE IF EXISTS ONLY public.user_claims DROP CONSTRAINT IF EXISTS "FK_user_claims_users_UserId";
ALTER TABLE IF EXISTS ONLY public.role_permissions DROP CONSTRAINT IF EXISTS "FK_role_permissions_roles_RoleId";
ALTER TABLE IF EXISTS ONLY public.role_permissions DROP CONSTRAINT IF EXISTS "FK_role_permissions_permissions_PermissionId";
ALTER TABLE IF EXISTS ONLY public.role_claims DROP CONSTRAINT IF EXISTS "FK_role_claims_roles_RoleId";
ALTER TABLE IF EXISTS ONLY public.organization_units DROP CONSTRAINT IF EXISTS "FK_organization_units_organization_units_ParentId";
ALTER TABLE IF EXISTS ONLY public.assets DROP CONSTRAINT IF EXISTS "FK_assets_organization_units_OrganizationUnitId";
ALTER TABLE IF EXISTS ONLY public.assets DROP CONSTRAINT IF EXISTS "FK_assets_asset_categories_CategoryId";
ALTER TABLE IF EXISTS ONLY public.asset_history DROP CONSTRAINT IF EXISTS "FK_asset_history_users_PerformedById";
ALTER TABLE IF EXISTS ONLY public.asset_history DROP CONSTRAINT IF EXISTS "FK_asset_history_assets_AssetId";
ALTER TABLE IF EXISTS ONLY public.asset_documents DROP CONSTRAINT IF EXISTS "FK_asset_documents_users_UploadedById";
ALTER TABLE IF EXISTS ONLY public.asset_documents DROP CONSTRAINT IF EXISTS "FK_asset_documents_assets_AssetId";
DROP INDEX IF EXISTS public."UserNameIndex";
DROP INDEX IF EXISTS public."RoleNameIndex";
DROP INDEX IF EXISTS public."IX_user_roles_RoleId";
DROP INDEX IF EXISTS public."IX_user_logins_UserId";
DROP INDEX IF EXISTS public."IX_user_claims_UserId";
DROP INDEX IF EXISTS public."IX_role_permissions_PermissionId";
DROP INDEX IF EXISTS public."IX_role_claims_RoleId";
DROP INDEX IF EXISTS public."IX_permissions_Name";
DROP INDEX IF EXISTS public."IX_organization_units_ParentId";
DROP INDEX IF EXISTS public."IX_organization_units_IsActive";
DROP INDEX IF EXISTS public."IX_organization_units_Code";
DROP INDEX IF EXISTS public."IX_audit_logs_UserId";
DROP INDEX IF EXISTS public."IX_audit_logs_Timestamp";
DROP INDEX IF EXISTS public."IX_audit_logs_EntityType_EntityId";
DROP INDEX IF EXISTS public."IX_audit_logs_Action";
DROP INDEX IF EXISTS public."IX_assets_Status";
DROP INDEX IF EXISTS public."IX_assets_SerialNumber";
DROP INDEX IF EXISTS public."IX_assets_OrganizationUnitId";
DROP INDEX IF EXISTS public."IX_assets_IsArchived";
DROP INDEX IF EXISTS public."IX_assets_CategoryId";
DROP INDEX IF EXISTS public."IX_assets_AssetNumber";
DROP INDEX IF EXISTS public."IX_asset_history_Timestamp";
DROP INDEX IF EXISTS public."IX_asset_history_PerformedById";
DROP INDEX IF EXISTS public."IX_asset_history_AssetId";
DROP INDEX IF EXISTS public."IX_asset_documents_UploadedById";
DROP INDEX IF EXISTS public."IX_asset_documents_StoredFileName";
DROP INDEX IF EXISTS public."IX_asset_documents_AssetId";
DROP INDEX IF EXISTS public."IX_asset_categories_Name";
DROP INDEX IF EXISTS public."IX_asset_categories_IsActive";
DROP INDEX IF EXISTS public."EmailIndex";
ALTER TABLE IF EXISTS ONLY public.users DROP CONSTRAINT IF EXISTS "PK_users";
ALTER TABLE IF EXISTS ONLY public.user_tokens DROP CONSTRAINT IF EXISTS "PK_user_tokens";
ALTER TABLE IF EXISTS ONLY public.user_roles DROP CONSTRAINT IF EXISTS "PK_user_roles";
ALTER TABLE IF EXISTS ONLY public.user_logins DROP CONSTRAINT IF EXISTS "PK_user_logins";
ALTER TABLE IF EXISTS ONLY public.user_claims DROP CONSTRAINT IF EXISTS "PK_user_claims";
ALTER TABLE IF EXISTS ONLY public.roles DROP CONSTRAINT IF EXISTS "PK_roles";
ALTER TABLE IF EXISTS ONLY public.role_permissions DROP CONSTRAINT IF EXISTS "PK_role_permissions";
ALTER TABLE IF EXISTS ONLY public.role_claims DROP CONSTRAINT IF EXISTS "PK_role_claims";
ALTER TABLE IF EXISTS ONLY public.permissions DROP CONSTRAINT IF EXISTS "PK_permissions";
ALTER TABLE IF EXISTS ONLY public.organization_units DROP CONSTRAINT IF EXISTS "PK_organization_units";
ALTER TABLE IF EXISTS ONLY public.audit_logs DROP CONSTRAINT IF EXISTS "PK_audit_logs";
ALTER TABLE IF EXISTS ONLY public.assets DROP CONSTRAINT IF EXISTS "PK_assets";
ALTER TABLE IF EXISTS ONLY public.asset_history DROP CONSTRAINT IF EXISTS "PK_asset_history";
ALTER TABLE IF EXISTS ONLY public.asset_documents DROP CONSTRAINT IF EXISTS "PK_asset_documents";
ALTER TABLE IF EXISTS ONLY public.asset_categories DROP CONSTRAINT IF EXISTS "PK_asset_categories";
ALTER TABLE IF EXISTS ONLY public."__EFMigrationsHistory" DROP CONSTRAINT IF EXISTS "PK___EFMigrationsHistory";
DROP TABLE IF EXISTS public.users;
DROP TABLE IF EXISTS public.user_tokens;
DROP TABLE IF EXISTS public.user_roles;
DROP TABLE IF EXISTS public.user_logins;
DROP TABLE IF EXISTS public.user_claims;
DROP TABLE IF EXISTS public.roles;
DROP TABLE IF EXISTS public.role_permissions;
DROP TABLE IF EXISTS public.role_claims;
DROP TABLE IF EXISTS public.permissions;
DROP TABLE IF EXISTS public.organization_units;
DROP TABLE IF EXISTS public.audit_logs;
DROP TABLE IF EXISTS public.assets;
DROP TABLE IF EXISTS public.asset_history;
DROP TABLE IF EXISTS public.asset_documents;
DROP TABLE IF EXISTS public.asset_categories;
DROP TABLE IF EXISTS public."__EFMigrationsHistory";
SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: __EFMigrationsHistory; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL
);


--
-- Name: asset_categories; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.asset_categories (
    "Id" uuid NOT NULL,
    "Name" character varying(100) NOT NULL,
    "Description" character varying(500),
    "IsActive" boolean NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL
);


--
-- Name: asset_documents; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.asset_documents (
    "Id" uuid NOT NULL,
    "AssetId" uuid NOT NULL,
    "OriginalFileName" character varying(500) NOT NULL,
    "StoredFileName" character varying(500) NOT NULL,
    "ContentType" character varying(100) NOT NULL,
    "FileSize" bigint NOT NULL,
    "DocumentType" character varying(100) NOT NULL,
    "UploadedById" uuid NOT NULL,
    "Description" character varying(500),
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL
);


--
-- Name: asset_history; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.asset_history (
    "Id" uuid NOT NULL,
    "AssetId" uuid NOT NULL,
    "Action" integer NOT NULL,
    "PreviousValue" character varying(1000),
    "NewValue" character varying(1000),
    "PerformedById" uuid NOT NULL,
    "Timestamp" timestamp with time zone NOT NULL,
    "Notes" character varying(500)
);


--
-- Name: assets; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.assets (
    "Id" uuid NOT NULL,
    "AssetNumber" character varying(50) NOT NULL,
    "Name" character varying(300) NOT NULL,
    "Description" character varying(1000),
    "CategoryId" uuid NOT NULL,
    "SerialNumber" character varying(200),
    "Manufacturer" character varying(200),
    "Model" character varying(200),
    "PurchaseDate" timestamp with time zone,
    "PurchaseCost" numeric(18,2),
    "Status" integer NOT NULL,
    "OrganizationUnitId" uuid NOT NULL,
    "IsArchived" boolean NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL
);


--
-- Name: audit_logs; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.audit_logs (
    "Id" uuid NOT NULL,
    "UserId" uuid,
    "UserName" character varying(200),
    "Action" integer NOT NULL,
    "EntityType" character varying(100),
    "EntityId" character varying(100),
    "PreviousValues" character varying(2000),
    "NewValues" character varying(2000),
    "Timestamp" timestamp with time zone NOT NULL,
    "IpAddress" character varying(50),
    "Notes" character varying(500)
);


--
-- Name: organization_units; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.organization_units (
    "Id" uuid NOT NULL,
    "Name" character varying(200) NOT NULL,
    "Code" character varying(50) NOT NULL,
    "Description" character varying(500),
    "ParentId" uuid,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL
);


--
-- Name: permissions; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.permissions (
    "Id" uuid NOT NULL,
    "Name" character varying(100) NOT NULL,
    "DisplayName" character varying(200) NOT NULL,
    "Category" character varying(100) NOT NULL,
    "Description" character varying(500)
);


--
-- Name: role_claims; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.role_claims (
    "Id" integer NOT NULL,
    "RoleId" uuid NOT NULL,
    "ClaimType" text,
    "ClaimValue" text
);


--
-- Name: role_claims_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

ALTER TABLE public.role_claims ALTER COLUMN "Id" ADD GENERATED BY DEFAULT AS IDENTITY (
    SEQUENCE NAME public."role_claims_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: role_permissions; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.role_permissions (
    "RoleId" uuid NOT NULL,
    "PermissionId" uuid NOT NULL,
    "AssignedAt" timestamp with time zone NOT NULL
);


--
-- Name: roles; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.roles (
    "Id" uuid NOT NULL,
    "Description" text,
    "Name" character varying(256),
    "NormalizedName" character varying(256),
    "ConcurrencyStamp" text
);


--
-- Name: user_claims; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.user_claims (
    "Id" integer NOT NULL,
    "UserId" uuid NOT NULL,
    "ClaimType" text,
    "ClaimValue" text
);


--
-- Name: user_claims_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

ALTER TABLE public.user_claims ALTER COLUMN "Id" ADD GENERATED BY DEFAULT AS IDENTITY (
    SEQUENCE NAME public."user_claims_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: user_logins; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.user_logins (
    "LoginProvider" text NOT NULL,
    "ProviderKey" text NOT NULL,
    "ProviderDisplayName" text,
    "UserId" uuid NOT NULL
);


--
-- Name: user_roles; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.user_roles (
    "UserId" uuid NOT NULL,
    "RoleId" uuid NOT NULL
);


--
-- Name: user_tokens; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.user_tokens (
    "UserId" uuid NOT NULL,
    "LoginProvider" text NOT NULL,
    "Name" text NOT NULL,
    "Value" text
);


--
-- Name: users; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public.users (
    "Id" uuid NOT NULL,
    "FirstName" text NOT NULL,
    "LastName" text NOT NULL,
    "IsActive" boolean NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "UserName" character varying(256),
    "NormalizedUserName" character varying(256),
    "Email" character varying(256),
    "NormalizedEmail" character varying(256),
    "EmailConfirmed" boolean NOT NULL,
    "PasswordHash" text,
    "SecurityStamp" text,
    "ConcurrencyStamp" text,
    "PhoneNumber" text,
    "PhoneNumberConfirmed" boolean NOT NULL,
    "TwoFactorEnabled" boolean NOT NULL,
    "LockoutEnd" timestamp with time zone,
    "LockoutEnabled" boolean NOT NULL,
    "AccessFailedCount" integer NOT NULL
);


--
-- Data for Name: __EFMigrationsHistory; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."__EFMigrationsHistory" ("MigrationId", "ProductVersion") FROM stdin;
20260809160755_InitialCreate	8.0.8
20260809160913_AddAssetCategoryTableName	8.0.8
20260813200004_AddPermissionsAndRolePermissions	8.0.8
\.


--
-- Data for Name: asset_categories; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public.asset_categories ("Id", "Name", "Description", "IsActive", "CreatedAt", "UpdatedAt") FROM stdin;
2a8d3d2c-8d66-41de-9a92-9c8baef835fa	Furniture	Office furniture	t	2026-08-10 12:22:04.913591+03	2026-08-10 12:22:04.913592+03
4ce50ef3-cd4d-48dc-8982-657623a12f38	Network Equipment	Routers, switches, access points	t	2026-08-10 12:22:04.913585+03	2026-08-10 12:22:04.913587+03
5c2f03a7-5f4f-42ee-9839-cf3f5f059b8b	Other	Miscellaneous assets	t	2026-08-10 12:22:04.913614+03	2026-08-10 12:22:04.913616+03
b6c6236e-9ba4-4844-9633-0a5a46efaccc	Server	Server hardware	t	2026-08-10 12:22:04.913579+03	2026-08-10 12:22:04.913581+03
d006b8f7-c90f-43ec-905a-68cc9a528722	Computer	Desktop computers	t	2026-08-10 12:22:04.913195+03	2026-08-10 12:22:04.913197+03
fbee5a38-6fd9-460b-871f-33cbb1d58b78	Laptop	Portable computers	t	2026-08-10 12:22:04.913573+03	2026-08-10 12:22:04.913574+03
fecc7bfe-d64e-4cbd-8841-f30cad666cb0	Office Equipment	Printers, scanners, etc.	t	2026-08-10 12:22:04.913603+03	2026-08-10 12:22:04.913604+03
e7309b1c-a0e8-4545-bf67-5bd6ebbb1bc3	Test Equipment		f	2026-08-11 19:26:18.603567+03	2026-08-13 22:57:38.06864+03
\.


--
-- Data for Name: asset_documents; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public.asset_documents ("Id", "AssetId", "OriginalFileName", "StoredFileName", "ContentType", "FileSize", "DocumentType", "UploadedById", "Description", "CreatedAt", "UpdatedAt") FROM stdin;
397eb32f-ed82-42a8-857b-079e48ffd5a9	1b56ce55-0e27-4101-8307-3c046dd4e3d3	Crypto- chapter-5.pdf	a1639a63-a2a7-4e0a-a47f-29752d1b52e5.pdf	application/pdf	1020980	Manual	cfe09b30-c52d-4940-8e58-15addc74b81b	this is sth	2026-08-11 19:15:07.596615+03	2026-08-11 19:15:07.596617+03
92c69087-c208-4d23-a57e-20a201289259	77d6f255-62d4-4b51-afb4-cf40a24ff00b	Chapter-4.pdf	7666c72d-8023-48d8-ae70-71f187920f1b.pdf	application/pdf	311222	Warranty	cfe09b30-c52d-4940-8e58-15addc74b81b	dwd	2026-08-12 23:00:04.174953+03	2026-08-12 23:00:04.174954+03
bb1ca7f8-9b4e-4fd4-814b-0ae657f85db0	35c57674-f8e3-413a-b665-ebda50399c19	Chapter-2.pdf	b351097a-abab-421a-9f70-5b25f53da212.pdf	application/pdf	561443	Invoice	f346e97a-42af-45e5-a59e-fac42f806b7a	fgdsgsdfg	2026-08-13 15:26:10.851869+03	2026-08-13 15:26:10.851871+03
e75d31f4-29bb-4249-8c42-25351deaabb3	35c57674-f8e3-413a-b665-ebda50399c19	Crypto- chapter-5.pdf	11d60080-5db1-4fc5-97b7-6b173f1a5f41.pdf	application/pdf	1020980	Warranty	f346e97a-42af-45e5-a59e-fac42f806b7a	kjhkjh	2026-08-13 15:34:40.516395+03	2026-08-13 15:34:40.516397+03
6f933246-f800-4dce-a323-3be3c208ed5b	35c57674-f8e3-413a-b665-ebda50399c19	kahsay.jpg	ce586b3a-4745-4fd9-ac71-9413d9925d4e.jpg	image/jpeg	46823	Image	cfe09b30-c52d-4940-8e58-15addc74b81b	dsfsf	2026-08-13 22:54:53.767089+03	2026-08-13 22:54:53.76709+03
\.


--
-- Data for Name: asset_history; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public.asset_history ("Id", "AssetId", "Action", "PreviousValue", "NewValue", "PerformedById", "Timestamp", "Notes") FROM stdin;
20c6e3ac-0159-452f-b8fc-037ee3c24f39	9e7cc1ba-1d3a-42b9-84ba-bf847ad5501e	1	\N	Asset created: Dell PowerEdge R750	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-10 12:22:05.304921+03	Initial seeded asset
424c3bd7-a16d-4e45-8e51-40a3cc9c1d51	f07e66e6-c30d-40da-abc5-e853e7cf871f	1	\N	Asset created: Dell Latitude 5540	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-10 12:22:05.304525+03	Initial seeded asset
57ac8f5a-7be0-4120-9273-2f7660c518e7	5002575f-1e29-482c-87bf-028daacd5233	1	\N	Asset created: Cisco Catalyst 2960	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-10 12:22:05.304924+03	Initial seeded asset
5ab9a6bf-95a8-4f52-a2f4-2ec398100402	1b56ce55-0e27-4101-8307-3c046dd4e3d3	1	\N	Asset created: MacBook Pro 14" M3	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-10 12:22:05.304932+03	Initial seeded asset
829022b4-00a6-4320-861a-b75c69170614	f1b1153d-788f-47c4-99e6-9cda784534cb	1	\N	Asset created: HP EliteBook 840	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-10 12:22:05.304917+03	Initial seeded asset
d19a710e-2350-4a9d-b45b-3d2d1dbf9dc5	721c7a68-494f-4824-8312-152fba06bc13	1	\N	Asset created: HP Desktop ProDesk 600	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-10 12:22:05.30493+03	Initial seeded asset
effb087c-b2ff-4140-9f33-8c7c266abf40	2fc43f59-8589-4a85-b6c2-fafb584ec783	1	\N	Asset created: Standing Desk - Executive	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-10 12:22:05.304927+03	Initial seeded asset
750423bd-785f-4686-8b11-7417eabd5686	eecd8525-5172-4559-bab8-7b3a9f345909	1	\N	Asset created: Test Laptop E2E	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-10 16:03:49.621515+03	Asset created
80f77cda-0c30-4065-b3ea-b44c0434c833	eecd8525-5172-4559-bab8-7b3a9f345909	7	\N	\N	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-10 16:54:16.776432+03	\N
3af4d855-a36f-4cb9-8cc7-dc1607e05867	1b56ce55-0e27-4101-8307-3c046dd4e3d3	5	\N	Crypto- chapter-5.pdf	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-11 19:15:07.666914+03	\N
55899ddf-96d3-4ace-9abc-3ef85688043d	34bfd7db-3b75-4ef0-8428-076b20c96bdc	1	\N	Asset created: Health Check Asset	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-11 19:26:19.126334+03	Asset created
943df5bd-ea80-4147-822a-4ea3fa94ecbd	34bfd7db-3b75-4ef0-8428-076b20c96bdc	2	{"name":"Health Check Asset","categoryId":"d006b8f7-c90f-43ec-905a-68cc9a528722"}	{"name":"Health Check Asset Updated","categoryId":"d006b8f7-c90f-43ec-905a-68cc9a528722"}	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-11 19:26:19.340682+03	\N
13f9c53a-97b8-4168-bca5-2d4263435f0c	34bfd7db-3b75-4ef0-8428-076b20c96bdc	4	Active	UnderMaintenance	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-11 19:26:19.46856+03	maintenance test
26ddc998-e8e9-48e1-bd09-450a6fe478e4	34bfd7db-3b75-4ef0-8428-076b20c96bdc	3	6cfbe840-fd9c-4584-9332-ca6ffe40b286	062c93e5-ca50-4d48-a140-d484d56e5c82	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-11 19:26:19.564937+03	\N
49ce7d32-4cd2-4473-b80c-278a146ad82c	0151eb7d-d320-4882-a76c-32b2ba8857cb	1	\N	Asset created: 	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-11 19:26:21.41563+03	Asset created
14156ce7-0bfc-4df1-9bd8-75c2995543b0	934154fb-36b9-4b76-a49d-e2784fa60aa0	1	\N	Asset created: Health Check Asset	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-11 19:27:33.425406+03	Asset created
c596635a-6e66-4e4c-8a25-03d07e90cfca	934154fb-36b9-4b76-a49d-e2784fa60aa0	2	{"name":"Health Check Asset","categoryId":"d006b8f7-c90f-43ec-905a-68cc9a528722"}	{"name":"Health Check Asset Updated","categoryId":"d006b8f7-c90f-43ec-905a-68cc9a528722"}	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-11 19:27:33.506788+03	\N
148c6c9a-e174-45a4-be6b-e477a9ead2cb	934154fb-36b9-4b76-a49d-e2784fa60aa0	4	Active	UnderMaintenance	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-11 19:27:33.561393+03	maintenance test
b7176c1c-a9fc-4803-a124-eb0775eaa0f5	934154fb-36b9-4b76-a49d-e2784fa60aa0	3	6cfbe840-fd9c-4584-9332-ca6ffe40b286	062c93e5-ca50-4d48-a140-d484d56e5c82	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-11 19:27:33.604435+03	\N
43e34e05-0ba5-463a-8a3a-62d83346b451	35c57674-f8e3-413a-b665-ebda50399c19	1	\N	Asset created: 	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-11 19:27:33.879989+03	Asset created
1d2ab9c8-a00f-4149-aae2-c96db56939d8	77d6f255-62d4-4b51-afb4-cf40a24ff00b	1	\N	Asset created: ffd	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-12 22:59:31.21915+03	Asset created
3004451c-e0e3-41da-a148-7246d11e93e0	77d6f255-62d4-4b51-afb4-cf40a24ff00b	5	\N	Chapter-4.pdf	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-12 23:00:04.222424+03	\N
583b97fb-f271-44d2-b66a-fcf4f379f80e	f1b1153d-788f-47c4-99e6-9cda784534cb	7	\N	\N	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-12 23:47:53.291008+03	\N
2a395b9c-f9bf-4cd5-ba85-3d641cd66dc6	35c57674-f8e3-413a-b665-ebda50399c19	5	\N	Crypto- chapter-5.pdf	f346e97a-42af-45e5-a59e-fac42f806b7a	2026-08-13 15:20:30.649196+03	\N
349cbfd5-13c8-4b3a-bb0c-911d09c75e4f	35c57674-f8e3-413a-b665-ebda50399c19	6	Crypto- chapter-5.pdf	\N	f346e97a-42af-45e5-a59e-fac42f806b7a	2026-08-13 15:25:56.344747+03	\N
ed1e82ed-4efe-4f02-ac7a-8ab016d80c05	35c57674-f8e3-413a-b665-ebda50399c19	5	\N	Chapter-2.pdf	f346e97a-42af-45e5-a59e-fac42f806b7a	2026-08-13 15:26:10.852189+03	\N
db8aa436-a3e2-4a25-b206-47fe43563150	35c57674-f8e3-413a-b665-ebda50399c19	5	\N	Crypto- chapter-5.pdf	f346e97a-42af-45e5-a59e-fac42f806b7a	2026-08-13 15:34:40.516725+03	\N
18dbc777-1884-4ac7-a553-5908a59fc3f9	0151eb7d-d320-4882-a76c-32b2ba8857cb	7	\N	\N	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-13 19:01:55.231331+03	\N
83602bf0-05fd-4217-9731-d5024c003ecd	35c57674-f8e3-413a-b665-ebda50399c19	5	\N	kahsay.jpg	cfe09b30-c52d-4940-8e58-15addc74b81b	2026-08-13 22:54:53.833632+03	\N
\.


--
-- Data for Name: assets; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public.assets ("Id", "AssetNumber", "Name", "Description", "CategoryId", "SerialNumber", "Manufacturer", "Model", "PurchaseDate", "PurchaseCost", "Status", "OrganizationUnitId", "IsArchived", "CreatedAt", "UpdatedAt") FROM stdin;
1b56ce55-0e27-4101-8307-3c046dd4e3d3	AST-20260810-00007	MacBook Pro 14" M3	\N	fbee5a38-6fd9-460b-871f-33cbb1d58b78	MBPM3-007	Apple	MacBook Pro 14" M3	2024-03-12 03:00:00+03	1999.00	2	3010b7a5-7a43-4611-9e17-be777e14559f	f	2026-08-10 12:22:05.130112+03	2026-08-10 12:22:05.130113+03
2fc43f59-8589-4a85-b6c2-fafb584ec783	AST-20260810-00005	Standing Desk - Executive	\N	2a8d3d2c-8d66-41de-9a92-9c8baef835fa	\N	VariDesk	ProDesk 60	2024-04-01 03:00:00+03	650.00	1	062c93e5-ca50-4d48-a140-d484d56e5c82	f	2026-08-10 12:22:05.130103+03	2026-08-10 12:22:05.130104+03
5002575f-1e29-482c-87bf-028daacd5233	AST-20260810-00004	Cisco Catalyst 2960	\N	4ce50ef3-cd4d-48dc-8982-657623a12f38	CISCO2960-004	Cisco	Catalyst 2960	2023-03-05 03:00:00+03	3200.00	1	e790c27c-5569-470c-93e9-f589c85eb484	f	2026-08-10 12:22:05.130099+03	2026-08-10 12:22:05.1301+03
721c7a68-494f-4824-8312-152fba06bc13	AST-20260810-00006	HP Desktop ProDesk 600	\N	d006b8f7-c90f-43ec-905a-68cc9a528722	HPPD600-006	HP	ProDesk 600 G9	2023-11-15 03:00:00+03	950.00	3	2adc5819-a632-44ae-8656-effaedf4c565	f	2026-08-10 12:22:05.130107+03	2026-08-10 12:22:05.130109+03
9e7cc1ba-1d3a-42b9-84ba-bf847ad5501e	AST-20260810-00003	Dell PowerEdge R750	\N	b6c6236e-9ba4-4844-9633-0a5a46efaccc	PE750-003	Dell	PowerEdge R750	2023-06-10 03:00:00+03	8500.00	1	e790c27c-5569-470c-93e9-f589c85eb484	f	2026-08-10 12:22:05.130094+03	2026-08-10 12:22:05.130096+03
f07e66e6-c30d-40da-abc5-e853e7cf871f	AST-20260810-00001	Dell Latitude 5540	\N	fbee5a38-6fd9-460b-871f-33cbb1d58b78	DL5540-001	Dell	Latitude 5540	2024-01-15 03:00:00+03	1200.00	4	3010b7a5-7a43-4611-9e17-be777e14559f	f	2026-08-10 12:22:05.128862+03	2026-08-10 12:22:05.128864+03
eecd8525-5172-4559-bab8-7b3a9f345909	AST-20260810-00008	Test Laptop E2E	\N	d006b8f7-c90f-43ec-905a-68cc9a528722	\N	\N	\N	\N	\N	1	6cfbe840-fd9c-4584-9332-ca6ffe40b286	t	2026-08-10 16:03:49.585997+03	2026-08-10 16:54:16.776247+03
34bfd7db-3b75-4ef0-8428-076b20c96bdc	AST-20260811-00001	Health Check Asset Updated	Updated via health check	d006b8f7-c90f-43ec-905a-68cc9a528722	\N	\N	\N	\N	\N	4	062c93e5-ca50-4d48-a140-d484d56e5c82	f	2026-08-11 19:26:19.12225+03	2026-08-11 19:26:19.564928+03
934154fb-36b9-4b76-a49d-e2784fa60aa0	AST-20260811-00003	Health Check Asset Updated	Updated via health check	d006b8f7-c90f-43ec-905a-68cc9a528722	\N	\N	\N	\N	\N	4	062c93e5-ca50-4d48-a140-d484d56e5c82	f	2026-08-11 19:27:33.424932+03	2026-08-11 19:27:33.604429+03
35c57674-f8e3-413a-b665-ebda50399c19	AST-20260811-00004		\N	d006b8f7-c90f-43ec-905a-68cc9a528722	\N	\N	\N	\N	\N	1	6cfbe840-fd9c-4584-9332-ca6ffe40b286	f	2026-08-11 19:27:33.879633+03	2026-08-11 19:27:33.879634+03
77d6f255-62d4-4b51-afb4-cf40a24ff00b	AST-20260812-00001	ffd	afad	d006b8f7-c90f-43ec-905a-68cc9a528722	345345345	sdafsd	asdsd	2026-08-20 00:00:00+03	54.98	2	3010b7a5-7a43-4611-9e17-be777e14559f	f	2026-08-12 22:59:31.115199+03	2026-08-12 22:59:31.115201+03
f1b1153d-788f-47c4-99e6-9cda784534cb	AST-20260810-00002	HP EliteBook 840	\N	fbee5a38-6fd9-460b-871f-33cbb1d58b78	HP840-002	HP	EliteBook 840 G10	2024-02-20 03:00:00+03	1350.00	4	0838cc38-f2f9-4031-bac0-af0f57469fa1	t	2026-08-10 12:22:05.130087+03	2026-08-12 23:47:53.290996+03
0151eb7d-d320-4882-a76c-32b2ba8857cb	AST-20260811-00002		\N	d006b8f7-c90f-43ec-905a-68cc9a528722	\N	\N	\N	\N	\N	1	6cfbe840-fd9c-4584-9332-ca6ffe40b286	t	2026-08-11 19:26:21.415282+03	2026-08-13 19:01:55.231097+03
\.


--
-- Data for Name: audit_logs; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public.audit_logs ("Id", "UserId", "UserName", "Action", "EntityType", "EntityId", "PreviousValues", "NewValues", "Timestamp", "IpAddress", "Notes") FROM stdin;
487a3479-a743-4a24-a6b9-b311d889cf8b	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-10 12:23:13.317359+03	\N	\N
b5e874df-80b3-4ef8-a136-d53c4f4b2b28	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-10 12:23:26.508629+03	\N	\N
d63e9734-bc81-4b1f-b304-09cf6f45fd4a	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-10 12:24:09.546015+03	\N	\N
55e237cf-f1b6-4862-a612-2d5ca1413b09	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-10 12:24:43.166542+03	\N	\N
3a56c64c-f620-468a-9e6a-c6adffad242f	\N	\N	2	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-10 12:25:30.794704+03	\N	Invalid password
e44f6024-bea1-4697-bd18-09a012121744	\N	\N	2	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-10 12:25:41.362599+03	\N	Invalid password
c03e2f61-356d-4db1-8f5d-cbad56d42bb9	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-10 13:28:22.290425+03	\N	\N
49139d8a-f3c6-45b0-9e64-c8a0df96d263	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-10 13:28:29.554497+03	\N	\N
6b7994a1-d5f1-40eb-a186-26c400308426	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-10 13:28:30.897529+03	\N	\N
b23def94-64e9-4b8c-8e4a-da6b1dfe64ad	\N	\N	1	User	885bd868-83f0-456b-b4c0-57a259b48755	\N	\N	2026-08-10 15:56:45.428233+03	\N	\N
9a4423d7-0bba-42b2-8c6f-80e43cd2bfe7	885bd868-83f0-456b-b4c0-57a259b48755	manager@raras.com	1	User	885bd868-83f0-456b-b4c0-57a259b48755	\N	\N	2026-08-10 15:56:48.754205+03	\N	\N
254fd69b-8162-4c53-8a6a-cec4d87532d3	\N	\N	1	User	a7414955-1773-467b-af15-5e6c25f82d38	\N	\N	2026-08-10 15:58:11.070767+03	\N	\N
cb81f253-949e-453a-b535-1200ec6c235a	a7414955-1773-467b-af15-5e6c25f82d38	viewer@raras.com	1	User	a7414955-1773-467b-af15-5e6c25f82d38	\N	\N	2026-08-10 15:58:14.77011+03	\N	\N
0aa21578-e635-4c87-8bb7-1f34b012c0b0	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-10 16:03:48.870602+03	\N	\N
a51e4b58-f1f5-4b70-8aad-b56022467928	\N	\N	2	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-10 16:03:49.216229+03	\N	Invalid password
84e4b365-ff89-4053-a963-939ee76fd457	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	14	Asset	eecd8525-5172-4559-bab8-7b3a9f345909	\N	{"name":"Test Laptop E2E","assetNumber":"AST-20260810-00008"}	2026-08-10 16:03:49.96639+03	\N	\N
dcfca8ff-6872-4c94-87d6-0717699e11b3	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-10 16:49:50.839557+03	\N	\N
26272cc9-eaf2-449a-9d82-782051566cb8	\N	\N	2	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-10 16:49:51.673989+03	\N	Invalid password
97c8881b-cdfd-4604-a77c-c6366cd62784	\N	\N	1	User	a7414955-1773-467b-af15-5e6c25f82d38	\N	\N	2026-08-10 16:49:53.00283+03	\N	\N
9629fd11-7d27-426d-96b9-6f955c68684d	\N	\N	1	User	885bd868-83f0-456b-b4c0-57a259b48755	\N	\N	2026-08-10 16:49:53.297323+03	\N	\N
dcee1050-8122-47bb-ad9e-c6ff318b23e5	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	6	User	a7414955-1773-467b-af15-5e6c25f82d38	\N	\N	2026-08-10 16:50:42.301503+03	\N	\N
2363f9d5-1bfb-498a-a494-f480c7e7dc44	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	7	User	a7414955-1773-467b-af15-5e6c25f82d38	\N	\N	2026-08-10 16:50:49.36614+03	\N	\N
15c10e6e-bcbe-43ad-87a9-d629d18688fd	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	16	Asset	eecd8525-5172-4559-bab8-7b3a9f345909	\N	\N	2026-08-10 16:54:16.968089+03	\N	\N
263dd0bb-7612-4988-a90b-0179a701979b	\N	\N	1	User	a7414955-1773-467b-af15-5e6c25f82d38	\N	\N	2026-08-10 17:11:59.09825+03	\N	\N
73c86715-a6ba-477f-8bbc-f55a6fe8d871	a7414955-1773-467b-af15-5e6c25f82d38	viewer@raras.com	1	User	a7414955-1773-467b-af15-5e6c25f82d38	\N	\N	2026-08-10 17:12:04.615992+03	\N	\N
391539f0-4fc4-49da-9001-c80327ba5432	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-10 17:17:42.940225+03	\N	\N
ae746aaf-b042-4bfb-ab35-1599b45aac4f	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-10 17:17:47.384971+03	\N	\N
5b9cfd81-fe44-470f-8b42-1214407f0367	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	22	AssetCategory	3759e859-4006-4a54-984c-9eeca63c1886	\N	\N	2026-08-10 21:07:54.618898+03	\N	\N
28a544b4-a5b3-491f-a4ab-1f3509152ea9	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-11 07:44:22.376801+03	\N	\N
2de68a3b-067c-499d-b1d3-e58bec2c060d	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-11 07:44:23.521625+03	\N	\N
33c816fd-92c5-4a8b-b8ac-005b1b2d4c28	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-11 07:44:27.746094+03	\N	\N
3fafd709-aee8-438e-8660-9984374f254f	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-11 07:44:37.325268+03	\N	\N
0ee59802-ccd4-4ed3-a294-444ffbc6dec6	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-11 14:22:59.844612+03	\N	\N
16f63796-f484-40e9-9027-3b71aef34ba5	\N	\N	1	User	885bd868-83f0-456b-b4c0-57a259b48755	\N	\N	2026-08-11 14:24:09.988466+03	\N	\N
2dc1b411-5366-44f0-96f4-afd0a4be8925	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-11 14:24:56.048925+03	\N	\N
53c6f88a-4316-4777-8dd2-fcfd7758b498	\N	\N	1	User	a7414955-1773-467b-af15-5e6c25f82d38	\N	\N	2026-08-11 19:12:19.382527+03	\N	\N
aadec5fe-31f4-4631-859f-fbb4df7171c0	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-11 19:13:50.768334+03	\N	\N
ccd1a8fc-e2e7-4fc9-b131-1b36387500fd	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	19	AssetDocument	397eb32f-ed82-42a8-857b-079e48ffd5a9	\N	{"fileName":"Crypto- chapter-5.pdf","assetId":"1b56ce55-0e27-4101-8307-3c046dd4e3d3"}	2026-08-11 19:15:07.864173+03	\N	\N
3a2ce1e9-53ca-4e53-8e92-5a584e98de92	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-11 19:26:16.913239+03	\N	\N
21cd60aa-e556-4b03-b050-1675cf2de4f9	\N	\N	1	User	885bd868-83f0-456b-b4c0-57a259b48755	\N	\N	2026-08-11 19:26:17.217974+03	\N	\N
f6c3ab6c-0bef-4d71-8907-ec09f3f2bd6d	\N	\N	1	User	a7414955-1773-467b-af15-5e6c25f82d38	\N	\N	2026-08-11 19:26:17.522022+03	\N	\N
93054386-72ce-4c42-9f73-58b10df02746	\N	\N	2	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-11 19:26:17.864177+03	\N	Invalid password
7702759f-753c-4c5c-8d05-d771e9465d4d	\N	\N	2	User	nobody@example.com	\N	\N	2026-08-11 19:26:17.904224+03	\N	User not found or inactive
8fee3e2f-1cab-4b44-989d-75428ca9affe	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	10	OrganizationUnit	7701925c-cfb9-4050-a5d9-ae2007783602	\N	{"name":"Check Unit","code":"CHK-TST-01"}	2026-08-11 19:26:18.271845+03	\N	\N
fd8263b8-72fe-4f63-b747-f058c3417673	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	21	AssetCategory	e7309b1c-a0e8-4545-bf67-5bd6ebbb1bc3	\N	{"name":"Test Equipment"}	2026-08-11 19:26:18.660062+03	\N	\N
9dc43924-d436-43af-b6f7-9d66e95ea3b9	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	14	Asset	34bfd7db-3b75-4ef0-8428-076b20c96bdc	\N	{"name":"Health Check Asset","assetNumber":"AST-20260811-00001"}	2026-08-11 19:26:19.217757+03	\N	\N
8ba41d03-6e0e-4330-b095-371fc98c60e6	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	15	Asset	34bfd7db-3b75-4ef0-8428-076b20c96bdc	{"name":"Health Check Asset","categoryId":"d006b8f7-c90f-43ec-905a-68cc9a528722"}	\N	2026-08-11 19:26:19.404296+03	\N	\N
509f9990-f6a8-4220-afe0-4a87d0d5db07	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	18	Asset	34bfd7db-3b75-4ef0-8428-076b20c96bdc	Active	UnderMaintenance	2026-08-11 19:26:19.493057+03	\N	\N
ee649cd4-2bd9-4b4b-a4b0-859e514e2f8b	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	17	Asset	34bfd7db-3b75-4ef0-8428-076b20c96bdc	{"orgUnitId":"6cfbe840-fd9c-4584-9332-ca6ffe40b286"}	{"orgUnitId":"062c93e5-ca50-4d48-a140-d484d56e5c82"}	2026-08-11 19:26:19.605977+03	\N	\N
3158f1b0-3ccb-4765-9f5e-e4ec30ea07a1	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	4	User	c2cedee9-52f6-478d-807a-a964f6e1028d	\N	{"email":"hcheck@raras.com"}	2026-08-11 19:26:20.60834+03	\N	\N
fc0c2ae9-646c-41cf-b9a1-35310f0d84fb	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	8	User	c2cedee9-52f6-478d-807a-a964f6e1028d	Viewer	Manager	2026-08-11 19:26:21.059343+03	\N	\N
3c361f38-0e37-4405-b1de-ed90e4239176	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	6	User	c2cedee9-52f6-478d-807a-a964f6e1028d	\N	\N	2026-08-11 19:26:21.125773+03	\N	\N
6501ed0f-2b8b-418d-85f1-8e179b695d1f	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	14	Asset	0151eb7d-d320-4882-a76c-32b2ba8857cb	\N	{"name":"","assetNumber":"AST-20260811-00002"}	2026-08-11 19:26:21.436229+03	\N	\N
c11c4003-5ceb-4fd7-8be6-73c6fbfbf646	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-11 19:27:32.150827+03	\N	\N
2ede458b-5ebb-42b5-b06c-291c68ee74ff	\N	\N	1	User	885bd868-83f0-456b-b4c0-57a259b48755	\N	\N	2026-08-11 19:27:32.486735+03	\N	\N
a8bfc86b-212d-4734-8ea1-abf3ba227861	\N	\N	1	User	a7414955-1773-467b-af15-5e6c25f82d38	\N	\N	2026-08-11 19:27:32.796264+03	\N	\N
bb6f9cdf-e5cb-4c48-ae19-b6996cd3add0	\N	\N	2	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-11 19:27:33.126002+03	\N	Invalid password
83afa61d-deb3-48eb-8975-02144e9f2c35	\N	\N	2	User	nobody@example.com	\N	\N	2026-08-11 19:27:33.152086+03	\N	User not found or inactive
a5a87760-1d0e-4e32-82f7-6ca6571b1eb6	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	14	Asset	934154fb-36b9-4b76-a49d-e2784fa60aa0	\N	{"name":"Health Check Asset","assetNumber":"AST-20260811-00003"}	2026-08-11 19:27:33.440132+03	\N	\N
a92d12b9-56ab-4cfb-a4e2-fb3ce8afba1e	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-13 18:45:14.067039+03	\N	\N
ea7ef805-0640-46f8-a2b9-43b052e33680	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	15	Asset	934154fb-36b9-4b76-a49d-e2784fa60aa0	{"name":"Health Check Asset","categoryId":"d006b8f7-c90f-43ec-905a-68cc9a528722"}	\N	2026-08-11 19:27:33.52943+03	\N	\N
54252be3-0e1b-497f-9e65-4db5eba8431b	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	18	Asset	934154fb-36b9-4b76-a49d-e2784fa60aa0	Active	UnderMaintenance	2026-08-11 19:27:33.573746+03	\N	\N
c792e979-b1f8-47ef-a80c-59f085b44caf	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	17	Asset	934154fb-36b9-4b76-a49d-e2784fa60aa0	{"orgUnitId":"6cfbe840-fd9c-4584-9332-ca6ffe40b286"}	{"orgUnitId":"062c93e5-ca50-4d48-a140-d484d56e5c82"}	2026-08-11 19:27:33.622646+03	\N	\N
2cb1b474-51a5-4e1d-b544-cfd416a4420f	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	14	Asset	35c57674-f8e3-413a-b665-ebda50399c19	\N	{"name":"","assetNumber":"AST-20260811-00004"}	2026-08-11 19:27:33.896075+03	\N	\N
ad989e21-7510-4b19-b460-7883d8fec95c	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-11 19:28:35.528411+03	\N	\N
5d2baebe-0abb-4b95-a75e-0710964f618d	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-12 20:11:22.657327+03	\N	\N
0e609a3e-e8b5-44e0-9cdb-0aadc8a313b9	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-12 20:11:25.699743+03	\N	\N
bfc068dc-8b7d-465c-844a-23694f3a25b5	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-12 21:09:00.318143+03	\N	\N
25f94361-9437-498a-b5f1-01d6e4e7e317	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-12 21:13:56.862478+03	\N	\N
309dc126-9cfa-4848-b2c2-820901e17849	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-12 22:28:52.320748+03	\N	\N
c728d4f1-db09-402f-9a94-e4421400b9b7	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	14	Asset	77d6f255-62d4-4b51-afb4-cf40a24ff00b	\N	{"name":"ffd","assetNumber":"AST-20260812-00001"}	2026-08-12 22:59:32.821115+03	\N	\N
ebc8db40-f82e-4f52-9199-2d7718830223	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	19	AssetDocument	92c69087-c208-4d23-a57e-20a201289259	\N	{"fileName":"Chapter-4.pdf","assetId":"77d6f255-62d4-4b51-afb4-cf40a24ff00b"}	2026-08-12 23:00:04.394259+03	\N	\N
d9314199-0393-40c4-846e-0c9c54316267	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	13	OrganizationUnit	3010b7a5-7a43-4611-9e17-be777e14559f	{"parentId":"062c93e5-ca50-4d48-a140-d484d56e5c82"}	{"parentId":"6cfbe840-fd9c-4584-9332-ca6ffe40b286"}	2026-08-12 23:03:53.719988+03	\N	\N
fd7e0765-f9ff-4bd2-bff8-8885b67c695f	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	13	OrganizationUnit	3010b7a5-7a43-4611-9e17-be777e14559f	{"parentId":"6cfbe840-fd9c-4584-9332-ca6ffe40b286"}	{"parentId":"062c93e5-ca50-4d48-a140-d484d56e5c82"}	2026-08-12 23:04:23.641353+03	\N	\N
1244445c-f2a1-455c-b3e6-890c3189978e	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	10	OrganizationUnit	0af232b4-46f5-4c06-a664-d158d8080dbe	\N	{"name":"dfgdg","code":"DFGD"}	2026-08-12 23:04:51.461726+03	\N	\N
3530fa12-8df5-48b5-b40c-9b9aec9d5737	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	12	OrganizationUnit	0af232b4-46f5-4c06-a664-d158d8080dbe	\N	\N	2026-08-12 23:04:57.300026+03	\N	\N
34e57f17-6a75-4e64-ada6-88cf0bbf2e11	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-12 23:42:02.534096+03	\N	\N
c8a4926b-1849-4320-84e6-75c79843f07c	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	16	Asset	f1b1153d-788f-47c4-99e6-9cda784534cb	\N	\N	2026-08-12 23:47:53.324293+03	\N	\N
487fb028-76e4-46df-adca-e7a142a62cd1	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-13 07:50:06.474161+03	\N	\N
769ff9cb-9b64-434d-b740-f60dfc796cc0	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-13 13:16:11.433202+03	\N	\N
e7351ab4-d09e-4553-8a85-97a880788e1e	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	4	User	259aa6f3-ac16-42c6-8b63-ed4d24665d37	\N	{"email":"kahsay21a@gmail.com"}	2026-08-13 13:18:03.202937+03	\N	\N
b8966127-8585-48d2-8912-26b3df6f38d6	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	6	User	259aa6f3-ac16-42c6-8b63-ed4d24665d37	\N	\N	2026-08-13 13:18:42.211183+03	\N	\N
3a24436a-c2d9-4034-a5be-34986787efcb	\N	\N	2	User	kahsay21a@gmail.com	\N	\N	2026-08-13 13:19:15.775233+03	\N	User not found or inactive
7babfaed-876c-4068-838e-e6bd75988f22	\N	\N	2	User	kahsay21a@gmail.com	\N	\N	2026-08-13 13:19:20.108492+03	\N	User not found or inactive
a06d0581-fa76-4fcb-a9b7-79d64ef58468	\N	\N	2	User	kahsay21a@gmail.com	\N	\N	2026-08-13 13:19:27.84247+03	\N	User not found or inactive
1d3a8236-1c8d-404f-a288-f43ba98cd5a7	\N	\N	2	User	kahsay21a@gmail.com	\N	\N	2026-08-13 13:19:32.002678+03	\N	User not found or inactive
647531d6-337d-495a-96e7-8fa64b34e6c3	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-13 13:19:45.399562+03	\N	\N
79c5f564-e4e4-43cb-b225-e1cfd18c64ba	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-13 13:19:47.946146+03	\N	\N
ab4fc351-8969-4134-b4f2-d9d2ce4fb817	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-13 13:19:58.551093+03	\N	\N
6b655df9-78f0-4dd4-9471-9e690196b5c9	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	7	User	259aa6f3-ac16-42c6-8b63-ed4d24665d37	\N	\N	2026-08-13 13:20:09.654033+03	\N	\N
00f4b111-e486-4012-98ae-7254dff0d028	\N	\N	2	User	259aa6f3-ac16-42c6-8b63-ed4d24665d37	\N	\N	2026-08-13 13:20:35.910329+03	\N	Invalid password
03a70871-e072-436a-8146-897a1758d1c3	\N	\N	2	User	259aa6f3-ac16-42c6-8b63-ed4d24665d37	\N	\N	2026-08-13 13:20:40.570953+03	\N	Invalid password
ce9beda5-f956-451a-a7a9-c9ab480e7b80	\N	\N	2	User	259aa6f3-ac16-42c6-8b63-ed4d24665d37	\N	\N	2026-08-13 13:20:44.205307+03	\N	Invalid password
484d3c12-9e07-4eac-bc2c-432a96414dce	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-13 13:20:56.392091+03	\N	\N
28b78e6e-80a7-4be5-924d-6f42035c3d5e	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-13 13:21:00.737353+03	\N	\N
884360f0-fdb0-4b35-9566-cde6f72a1372	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	8	User	259aa6f3-ac16-42c6-8b63-ed4d24665d37	Administrator	Administrator,Manager,Viewer	2026-08-13 13:21:24.079886+03	\N	\N
071244b3-9e4f-479d-bbed-b8efa00e791e	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	5	User	259aa6f3-ac16-42c6-8b63-ed4d24665d37	{"email":"kahsay21a@gmail.com"}	{"email":"kahsay21a@gmail.com"}	2026-08-13 13:21:38.285209+03	\N	\N
b55d23e3-54d4-45db-86fd-b53ab96f90f7	\N	\N	2	User	259aa6f3-ac16-42c6-8b63-ed4d24665d37	\N	\N	2026-08-13 13:22:30.682824+03	\N	Invalid password
85c2df88-bb4f-43ad-acc5-7c0d185643b3	\N	\N	2	User	259aa6f3-ac16-42c6-8b63-ed4d24665d37	\N	\N	2026-08-13 13:22:36.834583+03	\N	Invalid password
1f9ead19-1065-4349-b9de-e28eb4fd45f0	\N	\N	2	User	259aa6f3-ac16-42c6-8b63-ed4d24665d37	\N	\N	2026-08-13 13:22:39.661506+03	\N	Invalid password
48a82c0c-060b-4489-afb4-1bd17fade539	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-13 13:22:51.717011+03	\N	\N
62a00336-2741-4a43-bb20-ab335b35fb6c	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	4	User	f346e97a-42af-45e5-a59e-fac42f806b7a	\N	{"email":"admin3@raras.com"}	2026-08-13 13:23:54.670365+03	\N	\N
2fd2ced4-2730-419b-8de6-b6039288f24e	\N	\N	1	User	f346e97a-42af-45e5-a59e-fac42f806b7a	\N	\N	2026-08-13 13:24:19.893463+03	\N	\N
0460f71e-e3e8-492e-a655-7b8a3711f9b5	f346e97a-42af-45e5-a59e-fac42f806b7a	admin3@raras.com	6	User	259aa6f3-ac16-42c6-8b63-ed4d24665d37	\N	\N	2026-08-13 13:25:00.269136+03	\N	\N
69e8159e-03a9-4f5a-aec3-855fc773f874	\N	\N	1	User	f346e97a-42af-45e5-a59e-fac42f806b7a	\N	\N	2026-08-13 14:23:06.845007+03	\N	\N
a8fbc701-dadb-46dc-9147-f8861eb1da87	f346e97a-42af-45e5-a59e-fac42f806b7a	admin3@raras.com	23	AssetCategory	3759e859-4006-4a54-984c-9eeca63c1886	{"name":"Vehicle k"}	\N	2026-08-13 15:17:11.277937+03	\N	Category permanently deleted
77a16bd0-3bc4-4589-9358-999053e734ad	f346e97a-42af-45e5-a59e-fac42f806b7a	admin3@raras.com	19	AssetDocument	aa1a821e-67e6-4d5e-af44-a9ed1b69db39	\N	{"fileName":"Crypto- chapter-5.pdf","assetId":"35c57674-f8e3-413a-b665-ebda50399c19"}	2026-08-13 15:20:30.943199+03	\N	\N
9fd8b947-1d2a-4ac5-bc36-27a0132a5510	f346e97a-42af-45e5-a59e-fac42f806b7a	admin3@raras.com	20	AssetDocument	aa1a821e-67e6-4d5e-af44-a9ed1b69db39	\N	\N	2026-08-13 15:25:56.376744+03	\N	\N
7c0e7747-a2e2-4661-9ec8-f4e519aa3437	f346e97a-42af-45e5-a59e-fac42f806b7a	admin3@raras.com	19	AssetDocument	bb1ca7f8-9b4e-4fd4-814b-0ae657f85db0	\N	{"fileName":"Chapter-2.pdf","assetId":"35c57674-f8e3-413a-b665-ebda50399c19"}	2026-08-13 15:26:10.876254+03	\N	\N
0cbe5433-60fd-435a-81db-7e85048d912e	f346e97a-42af-45e5-a59e-fac42f806b7a	admin3@raras.com	19	AssetDocument	e75d31f4-29bb-4249-8c42-25351deaabb3	\N	{"fileName":"Crypto- chapter-5.pdf","assetId":"35c57674-f8e3-413a-b665-ebda50399c19"}	2026-08-13 15:34:40.581795+03	\N	\N
04a3c484-29d0-4b87-b5a7-454b91d016ef	f346e97a-42af-45e5-a59e-fac42f806b7a	admin3@raras.com	23	AssetCategory	09b39cb9-f685-4e19-a9ac-0c74f60130ac	{"name":"Software"}	\N	2026-08-13 15:41:16.235573+03	\N	Category permanently deleted
bd2fb18e-8bbf-4615-8c96-27117a39e4e0	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-13 18:39:47.431028+03	\N	\N
1b5a1154-821b-4fda-9696-66588eedb8db	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-13 18:42:50.437296+03	\N	\N
51522825-f026-4ed4-aa19-bde97bcf35e7	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	16	Asset	0151eb7d-d320-4882-a76c-32b2ba8857cb	\N	\N	2026-08-13 19:01:56.122686+03	\N	\N
5aaef679-da98-411c-806c-3334bfd0087a	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-13 19:04:24.221621+03	\N	\N
09b2571b-d4f3-4955-8dba-e92731aa3be3	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	11	OrganizationUnit	0af232b4-46f5-4c06-a664-d158d8080dbe	{"name":"dfgdg","code":"DFGD"}	{"name":"dfgdg","code":"DFGD"}	2026-08-13 19:04:42.250511+03	\N	\N
6429b02a-ce45-47e8-822a-d626f934fcb2	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	13	OrganizationUnit	0af232b4-46f5-4c06-a664-d158d8080dbe	{"parentId":"062c93e5-ca50-4d48-a140-d484d56e5c82"}	{"parentId":"6cfbe840-fd9c-4584-9332-ca6ffe40b286"}	2026-08-13 19:05:23.362939+03	\N	\N
5e1c9458-6f7b-40d5-bc36-f36bf4989ee3	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	13	OrganizationUnit	0af232b4-46f5-4c06-a664-d158d8080dbe	{"parentId":"6cfbe840-fd9c-4584-9332-ca6ffe40b286"}	{"parentId":"062c93e5-ca50-4d48-a140-d484d56e5c82"}	2026-08-13 19:05:37.14035+03	\N	\N
d917809b-1896-437b-a594-1ef3a397716d	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	10	OrganizationUnit	edfde979-7b57-4745-8362-9bee5355086b	\N	{"name":"Sample","code":"SDSDGF"}	2026-08-13 19:13:28.717908+03	\N	\N
e557ed9d-84c8-4279-bacc-42486dc01d21	\N	\N	1	User	a7414955-1773-467b-af15-5e6c25f82d38	\N	\N	2026-08-13 20:34:38.0853+03	\N	\N
db081ee1-de9d-49c5-b889-eaea8bcc784d	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-13 20:36:34.43376+03	\N	\N
18016e00-f47e-403e-8d30-6abce53503e3	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	19	AssetDocument	6f933246-f800-4dce-a323-3be3c208ed5b	\N	{"fileName":"kahsay.jpg","assetId":"35c57674-f8e3-413a-b665-ebda50399c19"}	2026-08-13 22:54:54.13318+03	\N	\N
d8674338-1fb6-458d-9930-86362e369dfc	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	23	AssetCategory	e7309b1c-a0e8-4545-bf67-5bd6ebbb1bc3	\N	\N	2026-08-13 22:57:27.692902+03	\N	\N
75f9487d-153b-4abe-9c90-2bfc064ff5c9	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	22	AssetCategory	e7309b1c-a0e8-4545-bf67-5bd6ebbb1bc3	\N	\N	2026-08-13 22:57:38.093038+03	\N	\N
d2d8c98a-7767-489e-b4c7-29d267295741	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-13 23:06:49.012469+03	\N	\N
75a329bb-1c5d-4c04-8620-61a52d553133	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-14 08:01:32.966611+03	\N	\N
fc67802b-c5e5-4a12-a51b-35688748d8c8	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-14 09:47:34.144859+03	\N	\N
2b5bc01f-8eff-4795-a59f-d37797a79cf8	\N	\N	1	User	885bd868-83f0-456b-b4c0-57a259b48755	\N	\N	2026-08-14 09:49:40.625541+03	\N	\N
816b9aa2-8b3e-4170-a902-09303f41a2c4	\N	\N	1	User	cfe09b30-c52d-4940-8e58-15addc74b81b	\N	\N	2026-08-14 09:51:01.299411+03	\N	\N
929ce502-6ed8-43ed-8dad-02ca071ba974	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	8	Role	d5fde352-67ae-4dc5-895e-edce1f31c5f9	\N	{"permissions":30}	2026-08-14 11:30:53.377442+03	\N	\N
ee8e82b1-c334-4ed5-9444-703366dcaf41	cfe09b30-c52d-4940-8e58-15addc74b81b	admin@raras.com	8	Role	d5fde352-67ae-4dc5-895e-edce1f31c5f9	\N	{"permissions":31}	2026-08-14 11:30:57.677614+03	\N	\N
\.


--
-- Data for Name: organization_units; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public.organization_units ("Id", "Name", "Code", "Description", "ParentId", "IsActive", "CreatedAt", "UpdatedAt") FROM stdin;
6cfbe840-fd9c-4584-9332-ca6ffe40b286	Head Office	HO	Main headquarters	\N	t	2026-08-10 12:22:04.706424+03	2026-08-10 12:22:04.706425+03
6f1ff432-a84d-4101-8b8a-ea2eb3c68d2c	Regional Office	RO	Regional operations	\N	t	2026-08-10 12:22:04.706713+03	2026-08-10 12:22:04.706714+03
062c93e5-ca50-4d48-a140-d484d56e5c82	Information Technology	HO-IT	\N	6cfbe840-fd9c-4584-9332-ca6ffe40b286	t	2026-08-10 12:22:04.826307+03	2026-08-10 12:22:04.826308+03
0838cc38-f2f9-4031-bac0-af0f57469fa1	Finance	HO-FIN	\N	6cfbe840-fd9c-4584-9332-ca6ffe40b286	t	2026-08-10 12:22:04.826114+03	2026-08-10 12:22:04.826115+03
2adc5819-a632-44ae-8656-effaedf4c565	Sales	RO-SALES	\N	6f1ff432-a84d-4101-8b8a-ea2eb3c68d2c	t	2026-08-10 12:22:04.826315+03	2026-08-10 12:22:04.826316+03
bbb2619d-5885-4c28-a6ce-9d99b7c3a194	Operations	RO-OPS	\N	6f1ff432-a84d-4101-8b8a-ea2eb3c68d2c	t	2026-08-10 12:22:04.826311+03	2026-08-10 12:22:04.826312+03
e131eb1a-f06f-4d4b-ade4-ead1df3d0b5a	Human Resources	HO-HR	\N	6cfbe840-fd9c-4584-9332-ca6ffe40b286	t	2026-08-10 12:22:04.826303+03	2026-08-10 12:22:04.826304+03
e790c27c-5569-470c-93e9-f589c85eb484	Infrastructure	HO-IT-INF	\N	062c93e5-ca50-4d48-a140-d484d56e5c82	t	2026-08-10 12:22:04.878237+03	2026-08-10 12:22:04.878239+03
7701925c-cfb9-4050-a5d9-ae2007783602	Check Unit	CHK-TST-01	\N	\N	t	2026-08-11 19:26:18.160435+03	2026-08-11 19:26:18.160457+03
3010b7a5-7a43-4611-9e17-be777e14559f	Software Development	HO-IT-DEV	\N	062c93e5-ca50-4d48-a140-d484d56e5c82	t	2026-08-10 12:22:04.878245+03	2026-08-12 23:04:23.626096+03
0af232b4-46f5-4c06-a664-d158d8080dbe	dfgdg	DFGD	dfg	062c93e5-ca50-4d48-a140-d484d56e5c82	f	2026-08-12 23:04:51.371984+03	2026-08-13 19:05:37.102728+03
edfde979-7b57-4745-8362-9bee5355086b	Sample	SDSDGF	Sample	062c93e5-ca50-4d48-a140-d484d56e5c82	t	2026-08-13 19:13:28.32388+03	2026-08-13 19:13:28.323882+03
\.


--
-- Data for Name: permissions; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public.permissions ("Id", "Name", "DisplayName", "Category", "Description") FROM stdin;
03082c67-f677-40a1-b2df-94a0e2d43272	Users.View	View Users	Users	Browse the user list
0518eaa4-01cf-4afe-b6ca-f7a45930cc76	Users.Edit	Edit Users	Users	Modify user details
128d08fd-d5bc-4e5a-8b72-24b0eb6f8c48	Assets.View	View Assets	Assets	Browse and search the asset list
177425c3-7c71-4375-9adc-03b2fdbbfce8	Categories.Edit	Edit Categories	Categories	Modify category details
18b75dca-3656-4ae3-9749-ccc2a8e1dfe4	Categories.Delete	Delete Categories	Categories	Archive or delete categories
1f41cdaa-694e-49d6-a37c-8caead327096	Audit.View	View Audit Logs	Audit	Access the system audit trail
2ea310a9-1f69-49e5-975a-6ce555a9a5ba	Assets.Delete	Delete Assets	Assets	Permanently delete assets
52a2a46b-a8a8-4a68-b142-acde31f32127	Assets.Edit	Edit Assets	Assets	Modify asset details
5620506b-c019-472c-9c3a-37bd002e5d8f	Assets.Assign	Assign Assets	Assets	Reassign assets to organizational units
5b7d7d22-a922-4350-aa10-c39d4328d742	Roles.Edit	Edit Roles	Roles	Modify role details
787a1c20-1279-4ad4-90aa-c69ef9c78de5	Assets.Archive	Archive Assets	Assets	Archive assets (soft delete)
7c12f434-2d74-4ffa-bb91-d3d018c7a8b7	Assets.Create	Create Assets	Assets	Register new assets in the system
7da2d9f0-5907-4c22-8077-9762ef95ce3d	Organization.Edit	Edit Units	Organization	Edit organizational unit details
833349b8-2c4f-404f-8fdb-4072cf7cba83	Organization.Delete	Archive Units	Organization	Archive organizational units
91f7a096-4c4d-482b-a33b-5efef6b2cdf4	Roles.Delete	Delete Roles	Roles	Delete roles from the system
95c4469b-8d81-4634-8951-684e7f23ec99	Categories.Create	Create Categories	Categories	Add new asset categories
a177e43e-e25b-4f53-83fe-98b33e6e3e58	Users.Create	Create Users	Users	Register new user accounts
aeb45632-b036-4a45-9185-d8baaa8cf4f6	Users.Delete	Delete Users	Users	Permanently delete user accounts
bb222924-7e37-4609-a041-b314333bdc2e	Categories.View	View Categories	Categories	Browse asset categories
c11f1dee-f160-4edd-819b-141543928a53	Dashboard.View	View Dashboard	Dashboard	Access the main dashboard and statistics
c1b479f8-aa78-4bd8-861b-4d4f2cb7d1a1	Organization.Create	Create Units	Organization	Create new organizational units
d1af1d9c-bac0-4063-963c-809188744433	Organization.View	View Organization	Organization	Browse the organizational hierarchy
d47f0c11-254e-48d5-aa05-e5126a28e204	Documents.Delete	Delete Documents	Documents	Remove documents from assets
d60f17cc-21ec-4882-ad9b-a2ee4839df37	Roles.Create	Create Roles	Roles	Create new roles
dcd8420e-b553-487f-ad6c-085a5d71b2d1	Documents.Upload	Upload Documents	Documents	Upload new documents to assets
e1dbb725-de2b-4686-b37e-a8eb72fc7fd2	Organization.Move	Move Units	Organization	Move units within the hierarchy
e487bc5a-c6e3-4ee0-b539-531b15b6be60	Users.ManageRoles	Manage User Roles	Users	Assign and remove roles from users
e61ac5e6-666f-4659-9514-af39c79b5b9a	Roles.View	View Roles	Roles	Browse roles and their permissions
ec44317e-f0fd-4997-8370-fe5d39ff13c1	Assets.ChangeStatus	Change Asset Status	Assets	Update the lifecycle status of assets
f2266307-5cf9-4155-9078-fda341a36b7c	Documents.View	View Documents	Documents	View and download asset documents
f2de6509-7638-4c02-8926-fbd7cdf9fabb	Roles.AssignPermissions	Assign Permissions	Roles	Assign or revoke permissions on roles
\.


--
-- Data for Name: role_claims; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public.role_claims ("Id", "RoleId", "ClaimType", "ClaimValue") FROM stdin;
\.


--
-- Data for Name: role_permissions; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public.role_permissions ("RoleId", "PermissionId", "AssignedAt") FROM stdin;
6f9f85a9-38f3-4466-960f-646cb81a850b	128d08fd-d5bc-4e5a-8b72-24b0eb6f8c48	2026-08-14 09:14:12.086661+03
6f9f85a9-38f3-4466-960f-646cb81a850b	52a2a46b-a8a8-4a68-b142-acde31f32127	2026-08-14 09:14:12.087228+03
6f9f85a9-38f3-4466-960f-646cb81a850b	5620506b-c019-472c-9c3a-37bd002e5d8f	2026-08-14 09:14:12.08748+03
6f9f85a9-38f3-4466-960f-646cb81a850b	787a1c20-1279-4ad4-90aa-c69ef9c78de5	2026-08-14 09:14:12.087637+03
6f9f85a9-38f3-4466-960f-646cb81a850b	7c12f434-2d74-4ffa-bb91-d3d018c7a8b7	2026-08-14 09:14:12.087783+03
6f9f85a9-38f3-4466-960f-646cb81a850b	7da2d9f0-5907-4c22-8077-9762ef95ce3d	2026-08-14 09:14:12.08799+03
6f9f85a9-38f3-4466-960f-646cb81a850b	bb222924-7e37-4609-a041-b314333bdc2e	2026-08-14 09:14:12.088156+03
6f9f85a9-38f3-4466-960f-646cb81a850b	c11f1dee-f160-4edd-819b-141543928a53	2026-08-14 09:14:12.088331+03
6f9f85a9-38f3-4466-960f-646cb81a850b	c1b479f8-aa78-4bd8-861b-4d4f2cb7d1a1	2026-08-14 09:14:12.088487+03
6f9f85a9-38f3-4466-960f-646cb81a850b	d1af1d9c-bac0-4063-963c-809188744433	2026-08-14 09:14:12.088697+03
6f9f85a9-38f3-4466-960f-646cb81a850b	d47f0c11-254e-48d5-aa05-e5126a28e204	2026-08-14 09:14:12.088861+03
6f9f85a9-38f3-4466-960f-646cb81a850b	dcd8420e-b553-487f-ad6c-085a5d71b2d1	2026-08-14 09:14:12.089034+03
6f9f85a9-38f3-4466-960f-646cb81a850b	ec44317e-f0fd-4997-8370-fe5d39ff13c1	2026-08-14 09:14:12.089215+03
6f9f85a9-38f3-4466-960f-646cb81a850b	f2266307-5cf9-4155-9078-fda341a36b7c	2026-08-14 09:14:12.089374+03
8c02f260-de0a-4dd1-bdf0-93ebe59a0f3b	128d08fd-d5bc-4e5a-8b72-24b0eb6f8c48	2026-08-14 09:14:12.095803+03
8c02f260-de0a-4dd1-bdf0-93ebe59a0f3b	bb222924-7e37-4609-a041-b314333bdc2e	2026-08-14 09:14:12.096443+03
8c02f260-de0a-4dd1-bdf0-93ebe59a0f3b	c11f1dee-f160-4edd-819b-141543928a53	2026-08-14 09:14:12.096612+03
8c02f260-de0a-4dd1-bdf0-93ebe59a0f3b	d1af1d9c-bac0-4063-963c-809188744433	2026-08-14 09:14:12.096766+03
8c02f260-de0a-4dd1-bdf0-93ebe59a0f3b	f2266307-5cf9-4155-9078-fda341a36b7c	2026-08-14 09:14:12.096927+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	03082c67-f677-40a1-b2df-94a0e2d43272	2026-08-14 11:30:57.648288+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	0518eaa4-01cf-4afe-b6ca-f7a45930cc76	2026-08-14 11:30:57.648294+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	128d08fd-d5bc-4e5a-8b72-24b0eb6f8c48	2026-08-14 11:30:57.648299+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	177425c3-7c71-4375-9adc-03b2fdbbfce8	2026-08-14 11:30:57.648304+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	18b75dca-3656-4ae3-9749-ccc2a8e1dfe4	2026-08-14 11:30:57.648309+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	1f41cdaa-694e-49d6-a37c-8caead327096	2026-08-14 11:30:57.648314+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	2ea310a9-1f69-49e5-975a-6ce555a9a5ba	2026-08-14 11:30:57.648319+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	52a2a46b-a8a8-4a68-b142-acde31f32127	2026-08-14 11:30:57.648324+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	5620506b-c019-472c-9c3a-37bd002e5d8f	2026-08-14 11:30:57.648333+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	5b7d7d22-a922-4350-aa10-c39d4328d742	2026-08-14 11:30:57.648338+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	787a1c20-1279-4ad4-90aa-c69ef9c78de5	2026-08-14 11:30:57.648342+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	7c12f434-2d74-4ffa-bb91-d3d018c7a8b7	2026-08-14 11:30:57.648347+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	7da2d9f0-5907-4c22-8077-9762ef95ce3d	2026-08-14 11:30:57.648351+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	833349b8-2c4f-404f-8fdb-4072cf7cba83	2026-08-14 11:30:57.648355+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	91f7a096-4c4d-482b-a33b-5efef6b2cdf4	2026-08-14 11:30:57.648359+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	95c4469b-8d81-4634-8951-684e7f23ec99	2026-08-14 11:30:57.648362+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	a177e43e-e25b-4f53-83fe-98b33e6e3e58	2026-08-14 11:30:57.648366+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	aeb45632-b036-4a45-9185-d8baaa8cf4f6	2026-08-14 11:30:57.64837+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	bb222924-7e37-4609-a041-b314333bdc2e	2026-08-14 11:30:57.648374+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	c11f1dee-f160-4edd-819b-141543928a53	2026-08-14 11:30:57.648378+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	c1b479f8-aa78-4bd8-861b-4d4f2cb7d1a1	2026-08-14 11:30:57.648382+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	d1af1d9c-bac0-4063-963c-809188744433	2026-08-14 11:30:57.648386+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	d47f0c11-254e-48d5-aa05-e5126a28e204	2026-08-14 11:30:57.64839+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	d60f17cc-21ec-4882-ad9b-a2ee4839df37	2026-08-14 11:30:57.648393+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	dcd8420e-b553-487f-ad6c-085a5d71b2d1	2026-08-14 11:30:57.648396+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	e1dbb725-de2b-4686-b37e-a8eb72fc7fd2	2026-08-14 11:30:57.6484+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	e487bc5a-c6e3-4ee0-b539-531b15b6be60	2026-08-14 11:30:57.648403+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	e61ac5e6-666f-4659-9514-af39c79b5b9a	2026-08-14 11:30:57.648407+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	ec44317e-f0fd-4997-8370-fe5d39ff13c1	2026-08-14 11:30:57.64841+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	f2266307-5cf9-4155-9078-fda341a36b7c	2026-08-14 11:30:57.648419+03
d5fde352-67ae-4dc5-895e-edce1f31c5f9	f2de6509-7638-4c02-8926-fbd7cdf9fabb	2026-08-14 11:30:57.64843+03
\.


--
-- Data for Name: roles; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public.roles ("Id", "Description", "Name", "NormalizedName", "ConcurrencyStamp") FROM stdin;
6f9f85a9-38f3-4466-960f-646cb81a850b	Manager role	Manager	MANAGER	\N
8c02f260-de0a-4dd1-bdf0-93ebe59a0f3b	Viewer role	Viewer	VIEWER	\N
d5fde352-67ae-4dc5-895e-edce1f31c5f9	Administrator role	Administrator	ADMINISTRATOR	2f70eb64-6fe8-4142-b421-043ab22c12b9
\.


--
-- Data for Name: user_claims; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public.user_claims ("Id", "UserId", "ClaimType", "ClaimValue") FROM stdin;
\.


--
-- Data for Name: user_logins; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public.user_logins ("LoginProvider", "ProviderKey", "ProviderDisplayName", "UserId") FROM stdin;
\.


--
-- Data for Name: user_roles; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public.user_roles ("UserId", "RoleId") FROM stdin;
cfe09b30-c52d-4940-8e58-15addc74b81b	d5fde352-67ae-4dc5-895e-edce1f31c5f9
885bd868-83f0-456b-b4c0-57a259b48755	6f9f85a9-38f3-4466-960f-646cb81a850b
a7414955-1773-467b-af15-5e6c25f82d38	8c02f260-de0a-4dd1-bdf0-93ebe59a0f3b
c2cedee9-52f6-478d-807a-a964f6e1028d	6f9f85a9-38f3-4466-960f-646cb81a850b
259aa6f3-ac16-42c6-8b63-ed4d24665d37	d5fde352-67ae-4dc5-895e-edce1f31c5f9
259aa6f3-ac16-42c6-8b63-ed4d24665d37	6f9f85a9-38f3-4466-960f-646cb81a850b
259aa6f3-ac16-42c6-8b63-ed4d24665d37	8c02f260-de0a-4dd1-bdf0-93ebe59a0f3b
f346e97a-42af-45e5-a59e-fac42f806b7a	d5fde352-67ae-4dc5-895e-edce1f31c5f9
\.


--
-- Data for Name: user_tokens; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public.user_tokens ("UserId", "LoginProvider", "Name", "Value") FROM stdin;
\.


--
-- Data for Name: users; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public.users ("Id", "FirstName", "LastName", "IsActive", "CreatedAt", "UpdatedAt", "UserName", "NormalizedUserName", "Email", "NormalizedEmail", "EmailConfirmed", "PasswordHash", "SecurityStamp", "ConcurrencyStamp", "PhoneNumber", "PhoneNumberConfirmed", "TwoFactorEnabled", "LockoutEnd", "LockoutEnabled", "AccessFailedCount") FROM stdin;
cfe09b30-c52d-4940-8e58-15addc74b81b	System	Admin	t	2026-08-10 12:22:03.281812+03	2026-08-10 12:22:03.281813+03	admin@raras.com	ADMIN@RARAS.COM	admin@raras.com	ADMIN@RARAS.COM	t	AQAAAAIAAYagAAAAEAik4v0aB72qLw4S3dIAUwuRVi2SVAtK7h4NB+kJshEVyC4obLBYkcD40jAdY6radA==	NOKJ2BEVUUDBZFC6TT5RM4PWMOJ6SOW6	5f472b27-e631-435b-bbd7-e3ab6a0967e0	\N	f	f	\N	t	0
885bd868-83f0-456b-b4c0-57a259b48755	Asset	Manager	t	2026-08-10 12:22:04.144382+03	2026-08-10 12:22:04.144384+03	manager@raras.com	MANAGER@RARAS.COM	manager@raras.com	MANAGER@RARAS.COM	t	AQAAAAIAAYagAAAAEIrrs1x2tt7f7WA0+RvVKfaTC3RFPeG39lXT1+D/SrQCIk6GUE/f8Ij3n3Uj62NYkA==	5IFC4NS3JVT4AXPFBMIVKP54D63A5CM2	b034c2ab-6891-4789-96c0-771470665c01	\N	f	f	\N	t	0
f346e97a-42af-45e5-a59e-fac42f806b7a	Kahsay	Tesfahun	t	2026-08-13 13:23:54.315011+03	2026-08-13 13:23:54.315012+03	admin3@raras.com	ADMIN3@RARAS.COM	admin3@raras.com	ADMIN3@RARAS.COM	t	AQAAAAIAAYagAAAAEKed74dgBkoTXhXIqiFOBp1rw0MpdGGlz/LS3GNsF6o16BmWVbYWiNS88Aq93+VzSw==	ETMWKQK6MHSPCT3FCWMLFC4GOOMLAPM4	ebaf4ee5-b68c-43c0-9c63-591193607873	\N	f	f	\N	t	0
259aa6f3-ac16-42c6-8b63-ed4d24665d37	Kahsay	Girmay	f	2026-08-13 13:18:02.594363+03	2026-08-13 13:25:00.2361+03	kahsay21a@gmail.com	KAHSAY21A@GMAIL.COM	kahsay21a@gmail.com	KAHSAY21A@GMAIL.COM	t	AQAAAAIAAYagAAAAEDvU0LY1VoqpzIu+Okj93FBKm7uy3FDDOnfS4B9qwytKNeYrr8X9z+aonskXECPXZg==	VP6V7JPG6U3NVTK3UCOIWRXLMHATNE2V	a7d754bd-0992-4297-ace2-8dc90a3ff270	\N	f	f	\N	t	0
a7414955-1773-467b-af15-5e6c25f82d38	Asset	Viewer	t	2026-08-10 12:22:04.400375+03	2026-08-10 16:50:49.335133+03	viewer@raras.com	VIEWER@RARAS.COM	viewer@raras.com	VIEWER@RARAS.COM	t	AQAAAAIAAYagAAAAECqfaUe56qlWV2SMMdUKcS0OSAVtF4sVgDgf1h9UwLi0+zkZ/p3vKrWceHrj+ARKQw==	36Z27WYSXWC6G7TMZFMHBVFG4PZ4FEEM	cbff95b9-7949-4a8e-b5c9-f42391b87bb9	\N	f	f	\N	t	0
c2cedee9-52f6-478d-807a-a964f6e1028d	Health	Check	f	2026-08-11 19:26:19.82279+03	2026-08-11 19:26:21.109734+03	hcheck@raras.com	HCHECK@RARAS.COM	hcheck@raras.com	HCHECK@RARAS.COM	t	AQAAAAIAAYagAAAAEK7FgefKCh1DMcaXqkYQsLFV2MjNgYQwCnDfRFpWrG2LIWrkf9Hyv4tSaRshcIhRaA==	7MV6BFK76OWUVRE2RC7HWESAKUH5JJYV	37cd0cc2-0c0f-4729-b0b8-35a08092e0af	\N	f	f	\N	t	0
\.


--
-- Name: role_claims_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."role_claims_Id_seq"', 1, false);


--
-- Name: user_claims_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."user_claims_Id_seq"', 1, false);


--
-- Name: __EFMigrationsHistory PK___EFMigrationsHistory; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."__EFMigrationsHistory"
    ADD CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId");


--
-- Name: asset_categories PK_asset_categories; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.asset_categories
    ADD CONSTRAINT "PK_asset_categories" PRIMARY KEY ("Id");


--
-- Name: asset_documents PK_asset_documents; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.asset_documents
    ADD CONSTRAINT "PK_asset_documents" PRIMARY KEY ("Id");


--
-- Name: asset_history PK_asset_history; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.asset_history
    ADD CONSTRAINT "PK_asset_history" PRIMARY KEY ("Id");


--
-- Name: assets PK_assets; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.assets
    ADD CONSTRAINT "PK_assets" PRIMARY KEY ("Id");


--
-- Name: audit_logs PK_audit_logs; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.audit_logs
    ADD CONSTRAINT "PK_audit_logs" PRIMARY KEY ("Id");


--
-- Name: organization_units PK_organization_units; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.organization_units
    ADD CONSTRAINT "PK_organization_units" PRIMARY KEY ("Id");


--
-- Name: permissions PK_permissions; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.permissions
    ADD CONSTRAINT "PK_permissions" PRIMARY KEY ("Id");


--
-- Name: role_claims PK_role_claims; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.role_claims
    ADD CONSTRAINT "PK_role_claims" PRIMARY KEY ("Id");


--
-- Name: role_permissions PK_role_permissions; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.role_permissions
    ADD CONSTRAINT "PK_role_permissions" PRIMARY KEY ("RoleId", "PermissionId");


--
-- Name: roles PK_roles; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.roles
    ADD CONSTRAINT "PK_roles" PRIMARY KEY ("Id");


--
-- Name: user_claims PK_user_claims; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.user_claims
    ADD CONSTRAINT "PK_user_claims" PRIMARY KEY ("Id");


--
-- Name: user_logins PK_user_logins; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.user_logins
    ADD CONSTRAINT "PK_user_logins" PRIMARY KEY ("LoginProvider", "ProviderKey");


--
-- Name: user_roles PK_user_roles; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.user_roles
    ADD CONSTRAINT "PK_user_roles" PRIMARY KEY ("UserId", "RoleId");


--
-- Name: user_tokens PK_user_tokens; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.user_tokens
    ADD CONSTRAINT "PK_user_tokens" PRIMARY KEY ("UserId", "LoginProvider", "Name");


--
-- Name: users PK_users; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT "PK_users" PRIMARY KEY ("Id");


--
-- Name: EmailIndex; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "EmailIndex" ON public.users USING btree ("NormalizedEmail");


--
-- Name: IX_asset_categories_IsActive; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_asset_categories_IsActive" ON public.asset_categories USING btree ("IsActive");


--
-- Name: IX_asset_categories_Name; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_asset_categories_Name" ON public.asset_categories USING btree ("Name");


--
-- Name: IX_asset_documents_AssetId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_asset_documents_AssetId" ON public.asset_documents USING btree ("AssetId");


--
-- Name: IX_asset_documents_StoredFileName; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_asset_documents_StoredFileName" ON public.asset_documents USING btree ("StoredFileName");


--
-- Name: IX_asset_documents_UploadedById; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_asset_documents_UploadedById" ON public.asset_documents USING btree ("UploadedById");


--
-- Name: IX_asset_history_AssetId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_asset_history_AssetId" ON public.asset_history USING btree ("AssetId");


--
-- Name: IX_asset_history_PerformedById; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_asset_history_PerformedById" ON public.asset_history USING btree ("PerformedById");


--
-- Name: IX_asset_history_Timestamp; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_asset_history_Timestamp" ON public.asset_history USING btree ("Timestamp");


--
-- Name: IX_assets_AssetNumber; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_assets_AssetNumber" ON public.assets USING btree ("AssetNumber");


--
-- Name: IX_assets_CategoryId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_assets_CategoryId" ON public.assets USING btree ("CategoryId");


--
-- Name: IX_assets_IsArchived; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_assets_IsArchived" ON public.assets USING btree ("IsArchived");


--
-- Name: IX_assets_OrganizationUnitId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_assets_OrganizationUnitId" ON public.assets USING btree ("OrganizationUnitId");


--
-- Name: IX_assets_SerialNumber; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_assets_SerialNumber" ON public.assets USING btree ("SerialNumber");


--
-- Name: IX_assets_Status; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_assets_Status" ON public.assets USING btree ("Status");


--
-- Name: IX_audit_logs_Action; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_audit_logs_Action" ON public.audit_logs USING btree ("Action");


--
-- Name: IX_audit_logs_EntityType_EntityId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_audit_logs_EntityType_EntityId" ON public.audit_logs USING btree ("EntityType", "EntityId");


--
-- Name: IX_audit_logs_Timestamp; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_audit_logs_Timestamp" ON public.audit_logs USING btree ("Timestamp");


--
-- Name: IX_audit_logs_UserId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_audit_logs_UserId" ON public.audit_logs USING btree ("UserId");


--
-- Name: IX_organization_units_Code; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_organization_units_Code" ON public.organization_units USING btree ("Code");


--
-- Name: IX_organization_units_IsActive; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_organization_units_IsActive" ON public.organization_units USING btree ("IsActive");


--
-- Name: IX_organization_units_ParentId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_organization_units_ParentId" ON public.organization_units USING btree ("ParentId");


--
-- Name: IX_permissions_Name; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_permissions_Name" ON public.permissions USING btree ("Name");


--
-- Name: IX_role_claims_RoleId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_role_claims_RoleId" ON public.role_claims USING btree ("RoleId");


--
-- Name: IX_role_permissions_PermissionId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_role_permissions_PermissionId" ON public.role_permissions USING btree ("PermissionId");


--
-- Name: IX_user_claims_UserId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_user_claims_UserId" ON public.user_claims USING btree ("UserId");


--
-- Name: IX_user_logins_UserId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_user_logins_UserId" ON public.user_logins USING btree ("UserId");


--
-- Name: IX_user_roles_RoleId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_user_roles_RoleId" ON public.user_roles USING btree ("RoleId");


--
-- Name: RoleNameIndex; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "RoleNameIndex" ON public.roles USING btree ("NormalizedName");


--
-- Name: UserNameIndex; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "UserNameIndex" ON public.users USING btree ("NormalizedUserName");


--
-- Name: asset_documents FK_asset_documents_assets_AssetId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.asset_documents
    ADD CONSTRAINT "FK_asset_documents_assets_AssetId" FOREIGN KEY ("AssetId") REFERENCES public.assets("Id") ON DELETE CASCADE;


--
-- Name: asset_documents FK_asset_documents_users_UploadedById; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.asset_documents
    ADD CONSTRAINT "FK_asset_documents_users_UploadedById" FOREIGN KEY ("UploadedById") REFERENCES public.users("Id") ON DELETE RESTRICT;


--
-- Name: asset_history FK_asset_history_assets_AssetId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.asset_history
    ADD CONSTRAINT "FK_asset_history_assets_AssetId" FOREIGN KEY ("AssetId") REFERENCES public.assets("Id") ON DELETE CASCADE;


--
-- Name: asset_history FK_asset_history_users_PerformedById; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.asset_history
    ADD CONSTRAINT "FK_asset_history_users_PerformedById" FOREIGN KEY ("PerformedById") REFERENCES public.users("Id") ON DELETE RESTRICT;


--
-- Name: assets FK_assets_asset_categories_CategoryId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.assets
    ADD CONSTRAINT "FK_assets_asset_categories_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES public.asset_categories("Id") ON DELETE RESTRICT;


--
-- Name: assets FK_assets_organization_units_OrganizationUnitId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.assets
    ADD CONSTRAINT "FK_assets_organization_units_OrganizationUnitId" FOREIGN KEY ("OrganizationUnitId") REFERENCES public.organization_units("Id") ON DELETE RESTRICT;


--
-- Name: organization_units FK_organization_units_organization_units_ParentId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.organization_units
    ADD CONSTRAINT "FK_organization_units_organization_units_ParentId" FOREIGN KEY ("ParentId") REFERENCES public.organization_units("Id") ON DELETE RESTRICT;


--
-- Name: role_claims FK_role_claims_roles_RoleId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.role_claims
    ADD CONSTRAINT "FK_role_claims_roles_RoleId" FOREIGN KEY ("RoleId") REFERENCES public.roles("Id") ON DELETE CASCADE;


--
-- Name: role_permissions FK_role_permissions_permissions_PermissionId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.role_permissions
    ADD CONSTRAINT "FK_role_permissions_permissions_PermissionId" FOREIGN KEY ("PermissionId") REFERENCES public.permissions("Id") ON DELETE CASCADE;


--
-- Name: role_permissions FK_role_permissions_roles_RoleId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.role_permissions
    ADD CONSTRAINT "FK_role_permissions_roles_RoleId" FOREIGN KEY ("RoleId") REFERENCES public.roles("Id") ON DELETE CASCADE;


--
-- Name: user_claims FK_user_claims_users_UserId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.user_claims
    ADD CONSTRAINT "FK_user_claims_users_UserId" FOREIGN KEY ("UserId") REFERENCES public.users("Id") ON DELETE CASCADE;


--
-- Name: user_logins FK_user_logins_users_UserId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.user_logins
    ADD CONSTRAINT "FK_user_logins_users_UserId" FOREIGN KEY ("UserId") REFERENCES public.users("Id") ON DELETE CASCADE;


--
-- Name: user_roles FK_user_roles_roles_RoleId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.user_roles
    ADD CONSTRAINT "FK_user_roles_roles_RoleId" FOREIGN KEY ("RoleId") REFERENCES public.roles("Id") ON DELETE CASCADE;


--
-- Name: user_roles FK_user_roles_users_UserId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.user_roles
    ADD CONSTRAINT "FK_user_roles_users_UserId" FOREIGN KEY ("UserId") REFERENCES public.users("Id") ON DELETE CASCADE;


--
-- Name: user_tokens FK_user_tokens_users_UserId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public.user_tokens
    ADD CONSTRAINT "FK_user_tokens_users_UserId" FOREIGN KEY ("UserId") REFERENCES public.users("Id") ON DELETE CASCADE;


--
-- PostgreSQL database dump complete
--

\unrestrict Wj3SIiHePhmIspLiGf2BPPOZkk62x2w4qKMnYsLRUMAudFoilZE6ceTEI5AD4j8

