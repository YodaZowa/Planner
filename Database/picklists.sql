/*
 Navicat Premium Dump SQL

 Source Server         : localhost
 Source Server Type    : PostgreSQL
 Source Server Version : 170006 (170006)
 Source Host           : localhost:5432
 Source Catalog        : planner
 Source Schema         : picklists

 Target Server Type    : PostgreSQL
 Target Server Version : 170006 (170006)
 File Encoding         : 65001

 Date: 01/12/2026 13:04:05
*/


-- ----------------------------
-- Sequence structure for z_attachment_type_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "picklists"."z_attachment_type_id_seq";
CREATE SEQUENCE "picklists"."z_attachment_type_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for z_bucket_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "picklists"."z_bucket_id_seq";
CREATE SEQUENCE "picklists"."z_bucket_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for z_meeting_type_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "picklists"."z_meeting_type_id_seq";
CREATE SEQUENCE "picklists"."z_meeting_type_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for z_priority_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "picklists"."z_priority_id_seq";
CREATE SEQUENCE "picklists"."z_priority_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for z_project_status_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "picklists"."z_project_status_id_seq";
CREATE SEQUENCE "picklists"."z_project_status_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for z_task_status_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "picklists"."z_task_status_id_seq";
CREATE SEQUENCE "picklists"."z_task_status_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Table structure for z_attachment_type
-- ----------------------------
DROP TABLE IF EXISTS "picklists"."z_attachment_type";
CREATE TABLE "picklists"."z_attachment_type" (
  "id" int4 NOT NULL DEFAULT nextval('z_attachment_type_id_seq'::regclass),
  "definition" varchar(100) COLLATE "pg_catalog"."default",
  "definition_long" varchar(500) COLLATE "pg_catalog"."default",
  "filter" varchar(100) COLLATE "pg_catalog"."default",
  "lov_filter" int4,
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Records of z_attachment_type
-- ----------------------------
INSERT INTO "picklists"."z_attachment_type" VALUES (1, 'Minuta', NULL, NULL, NULL, 1);
INSERT INTO "picklists"."z_attachment_type" VALUES (2, 'Document de analiza', NULL, NULL, NULL, 1);
INSERT INTO "picklists"."z_attachment_type" VALUES (3, 'Altele', NULL, NULL, NULL, 1);

-- ----------------------------
-- Table structure for z_bucket
-- ----------------------------
DROP TABLE IF EXISTS "picklists"."z_bucket";
CREATE TABLE "picklists"."z_bucket" (
  "id" int4 NOT NULL DEFAULT nextval('z_bucket_id_seq'::regclass),
  "definition" varchar(100) COLLATE "pg_catalog"."default",
  "definition_long" varchar(500) COLLATE "pg_catalog"."default",
  "filter" varchar(100) COLLATE "pg_catalog"."default",
  "lov_filter" int4,
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Records of z_bucket
-- ----------------------------
INSERT INTO "picklists"."z_bucket" VALUES (1, 'Dezvoltare', NULL, NULL, NULL, 1);
INSERT INTO "picklists"."z_bucket" VALUES (2, 'Bug', NULL, NULL, NULL, 1);
INSERT INTO "picklists"."z_bucket" VALUES (3, 'Document', NULL, NULL, NULL, 1);

-- ----------------------------
-- Table structure for z_meeting_type
-- ----------------------------
DROP TABLE IF EXISTS "picklists"."z_meeting_type";
CREATE TABLE "picklists"."z_meeting_type" (
  "id" int4 NOT NULL DEFAULT nextval('z_meeting_type_id_seq'::regclass),
  "definition" varchar(100) COLLATE "pg_catalog"."default",
  "definition_long" varchar(500) COLLATE "pg_catalog"."default",
  "filter" varchar(100) COLLATE "pg_catalog"."default",
  "lov_filter" int4,
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Records of z_meeting_type
-- ----------------------------
INSERT INTO "picklists"."z_meeting_type" VALUES (1, 'Online', NULL, NULL, NULL, 1);
INSERT INTO "picklists"."z_meeting_type" VALUES (2, 'La sediul clientului', NULL, NULL, NULL, 1);

-- ----------------------------
-- Table structure for z_priority
-- ----------------------------
DROP TABLE IF EXISTS "picklists"."z_priority";
CREATE TABLE "picklists"."z_priority" (
  "id" int4 NOT NULL DEFAULT nextval('z_priority_id_seq'::regclass),
  "definition" varchar(100) COLLATE "pg_catalog"."default",
  "definition_long" varchar(500) COLLATE "pg_catalog"."default",
  "filter" varchar(100) COLLATE "pg_catalog"."default",
  "lov_filter" int4,
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Records of z_priority
-- ----------------------------
INSERT INTO "picklists"."z_priority" VALUES (1, 'Nu e urgent', NULL, NULL, NULL, 1);
INSERT INTO "picklists"."z_priority" VALUES (2, 'Urgent', NULL, NULL, NULL, 1);
INSERT INTO "picklists"."z_priority" VALUES (3, 'Nice to have', NULL, NULL, NULL, 1);
INSERT INTO "picklists"."z_priority" VALUES (4, 'Idee pentru viitor', NULL, NULL, NULL, 1);

-- ----------------------------
-- Table structure for z_project_status
-- ----------------------------
DROP TABLE IF EXISTS "picklists"."z_project_status";
CREATE TABLE "picklists"."z_project_status" (
  "id" int4 NOT NULL DEFAULT nextval('z_project_status_id_seq'::regclass),
  "definition" varchar(100) COLLATE "pg_catalog"."default",
  "definition_long" varchar(500) COLLATE "pg_catalog"."default",
  "filter" varchar(100) COLLATE "pg_catalog"."default",
  "lov_filter" int4,
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Records of z_project_status
-- ----------------------------
INSERT INTO "picklists"."z_project_status" VALUES (1, 'Neînceput', NULL, NULL, NULL, 1);
INSERT INTO "picklists"."z_project_status" VALUES (2, 'În lucru', NULL, NULL, NULL, 1);
INSERT INTO "picklists"."z_project_status" VALUES (3, 'Finalizat', NULL, NULL, NULL, 1);
INSERT INTO "picklists"."z_project_status" VALUES (4, 'Renunțat', NULL, NULL, NULL, 1);
INSERT INTO "picklists"."z_project_status" VALUES (5, 'Necesită informații', NULL, NULL, NULL, 1);

-- ----------------------------
-- Table structure for z_task_status
-- ----------------------------
DROP TABLE IF EXISTS "picklists"."z_task_status";
CREATE TABLE "picklists"."z_task_status" (
  "id" int4 NOT NULL DEFAULT nextval('z_task_status_id_seq'::regclass),
  "definition" varchar(100) COLLATE "pg_catalog"."default",
  "definition_long" varchar(500) COLLATE "pg_catalog"."default",
  "filter" varchar(100) COLLATE "pg_catalog"."default",
  "lov_filter" int4,
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Records of z_task_status
-- ----------------------------
INSERT INTO "picklists"."z_task_status" VALUES (1, 'Neînceput', NULL, NULL, NULL, 1);
INSERT INTO "picklists"."z_task_status" VALUES (2, 'În lucru', NULL, NULL, NULL, 1);
INSERT INTO "picklists"."z_task_status" VALUES (3, 'Finalizat', NULL, NULL, NULL, 1);
INSERT INTO "picklists"."z_task_status" VALUES (4, 'Renunțat', NULL, NULL, NULL, 1);
INSERT INTO "picklists"."z_task_status" VALUES (5, 'Necesită informații', NULL, NULL, NULL, 1);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "picklists"."z_attachment_type_id_seq"
OWNED BY "picklists"."z_attachment_type"."id";
SELECT setval('"picklists"."z_attachment_type_id_seq"', 3, true);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "picklists"."z_bucket_id_seq"
OWNED BY "picklists"."z_bucket"."id";
SELECT setval('"picklists"."z_bucket_id_seq"', 3, true);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "picklists"."z_meeting_type_id_seq"
OWNED BY "picklists"."z_meeting_type"."id";
SELECT setval('"picklists"."z_meeting_type_id_seq"', 2, true);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "picklists"."z_priority_id_seq"
OWNED BY "picklists"."z_priority"."id";
SELECT setval('"picklists"."z_priority_id_seq"', 4, true);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "picklists"."z_project_status_id_seq"
OWNED BY "picklists"."z_project_status"."id";
SELECT setval('"picklists"."z_project_status_id_seq"', 5, true);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "picklists"."z_task_status_id_seq"
OWNED BY "picklists"."z_task_status"."id";
SELECT setval('"picklists"."z_task_status_id_seq"', 5, true);

-- ----------------------------
-- Primary Key structure for table z_attachment_type
-- ----------------------------
ALTER TABLE "picklists"."z_attachment_type" ADD CONSTRAINT "z_attachment_type_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Primary Key structure for table z_bucket
-- ----------------------------
ALTER TABLE "picklists"."z_bucket" ADD CONSTRAINT "z_bucket_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Primary Key structure for table z_meeting_type
-- ----------------------------
ALTER TABLE "picklists"."z_meeting_type" ADD CONSTRAINT "z_meeting_type_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Primary Key structure for table z_priority
-- ----------------------------
ALTER TABLE "picklists"."z_priority" ADD CONSTRAINT "z_priority_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Primary Key structure for table z_project_status
-- ----------------------------
ALTER TABLE "picklists"."z_project_status" ADD CONSTRAINT "z_project_status_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Primary Key structure for table z_task_status
-- ----------------------------
ALTER TABLE "picklists"."z_task_status" ADD CONSTRAINT "z_task_status_pkey" PRIMARY KEY ("id");
