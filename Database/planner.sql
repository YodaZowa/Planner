/*
 Navicat Premium Dump SQL

 Source Server         : localhost
 Source Server Type    : PostgreSQL
 Source Server Version : 170006 (170006)
 Source Host           : localhost:5432
 Source Catalog        : planner
 Source Schema         : planner

 Target Server Type    : PostgreSQL
 Target Server Version : 170006 (170006)
 File Encoding         : 65001

 Date: 01/12/2026 13:03:58
*/


-- ----------------------------
-- Sequence structure for client_attachments_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "planner"."client_attachments_id_seq";
CREATE SEQUENCE "planner"."client_attachments_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for client_notes_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "planner"."client_notes_id_seq";
CREATE SEQUENCE "planner"."client_notes_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 9223372036854775807
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for clients_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "planner"."clients_id_seq";
CREATE SEQUENCE "planner"."clients_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for meetings_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "planner"."meetings_id_seq";
CREATE SEQUENCE "planner"."meetings_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for project_attachments_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "planner"."project_attachments_id_seq";
CREATE SEQUENCE "planner"."project_attachments_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for project_members_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "planner"."project_members_id_seq";
CREATE SEQUENCE "planner"."project_members_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for project_notes_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "planner"."project_notes_id_seq";
CREATE SEQUENCE "planner"."project_notes_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 9223372036854775807
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for projects_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "planner"."projects_id_seq";
CREATE SEQUENCE "planner"."projects_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for task_attachments_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "planner"."task_attachments_id_seq";
CREATE SEQUENCE "planner"."task_attachments_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for task_item_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "planner"."task_item_id_seq";
CREATE SEQUENCE "planner"."task_item_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for task_notes_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "planner"."task_notes_id_seq";
CREATE SEQUENCE "planner"."task_notes_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for tasks_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "planner"."tasks_id_seq";
CREATE SEQUENCE "planner"."tasks_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Sequence structure for users_id_seq
-- ----------------------------
DROP SEQUENCE IF EXISTS "planner"."users_id_seq";
CREATE SEQUENCE "planner"."users_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

-- ----------------------------
-- Table structure for client_attachments
-- ----------------------------
DROP TABLE IF EXISTS "planner"."client_attachments";
CREATE TABLE "planner"."client_attachments" (
  "id" int4 NOT NULL DEFAULT nextval('client_attachments_id_seq'::regclass),
  "id_client" int4,
  "id_z_attachment_type" int4,
  "filename" varchar(200) COLLATE "pg_catalog"."default",
  "file_type" varchar(200) COLLATE "pg_catalog"."default",
  "file_location" varchar(500) COLLATE "pg_catalog"."default",
  "description" text COLLATE "pg_catalog"."default",
  "created_by" int4,
  "modified_by" int4,
  "created_at" timestamp(6),
  "modified_at" timestamp(6),
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Table structure for client_notes
-- ----------------------------
DROP TABLE IF EXISTS "planner"."client_notes";
CREATE TABLE "planner"."client_notes" (
  "id" int4 NOT NULL DEFAULT nextval('client_notes_id_seq'::regclass),
  "id_client" int4,
  "description" text COLLATE "pg_catalog"."default",
  "completed_at" date,
  "created_by" int4,
  "modified_by" int4,
  "created_at" timestamp(6),
  "modified_at" timestamp(6),
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Table structure for clients
-- ----------------------------
DROP TABLE IF EXISTS "planner"."clients";
CREATE TABLE "planner"."clients" (
  "id" int4 NOT NULL DEFAULT nextval('clients_id_seq'::regclass),
  "name" varchar(200) COLLATE "pg_catalog"."default",
  "description" text COLLATE "pg_catalog"."default",
  "created_by" int4,
  "modified_by" int4,
  "created_at" timestamp(6),
  "modified_at" timestamp(6),
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Table structure for meetings
-- ----------------------------
DROP TABLE IF EXISTS "planner"."meetings";
CREATE TABLE "planner"."meetings" (
  "id" int4 NOT NULL DEFAULT nextval('meetings_id_seq'::regclass),
  "id_client" int4,
  "id_project" int4,
  "title" varchar(200) COLLATE "pg_catalog"."default",
  "start_date" date,
  "end_date" date,
  "id_z_meeting_type" int4,
  "purpose" text COLLATE "pg_catalog"."default",
  "participants" text COLLATE "pg_catalog"."default",
  "conclusions" text COLLATE "pg_catalog"."default",
  "created_by" int4,
  "modified_by" int4,
  "created_at" timestamp(0),
  "modified_at" timestamp(0),
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Table structure for project_attachments
-- ----------------------------
DROP TABLE IF EXISTS "planner"."project_attachments";
CREATE TABLE "planner"."project_attachments" (
  "id" int4 NOT NULL DEFAULT nextval('project_attachments_id_seq'::regclass),
  "id_project" int4,
  "id_z_attachment_type" int4,
  "filename" varchar(200) COLLATE "pg_catalog"."default",
  "file_type" varchar(200) COLLATE "pg_catalog"."default",
  "file_location" varchar(500) COLLATE "pg_catalog"."default",
  "description" text COLLATE "pg_catalog"."default",
  "created_by" int4,
  "modified_by" int4,
  "created_at" timestamp(6),
  "modified_at" timestamp(6),
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Table structure for project_members
-- ----------------------------
DROP TABLE IF EXISTS "planner"."project_members";
CREATE TABLE "planner"."project_members" (
  "id" int4 NOT NULL DEFAULT nextval('project_members_id_seq'::regclass),
  "id_project" int4,
  "id_user" int4,
  "created_by" int4,
  "modified_by" int4,
  "created_at" timestamp(0),
  "modified_at" timestamp(0),
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Table structure for project_notes
-- ----------------------------
DROP TABLE IF EXISTS "planner"."project_notes";
CREATE TABLE "planner"."project_notes" (
  "id" int4 NOT NULL DEFAULT nextval('project_notes_id_seq'::regclass),
  "id_project" int4,
  "description" text COLLATE "pg_catalog"."default",
  "completed_at" date,
  "created_by" int4,
  "modified_by" int4,
  "created_at" timestamp(6),
  "modified_at" timestamp(6),
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Table structure for projects
-- ----------------------------
DROP TABLE IF EXISTS "planner"."projects";
CREATE TABLE "planner"."projects" (
  "id" int4 NOT NULL DEFAULT nextval('projects_id_seq'::regclass),
  "id_client" int4,
  "name" varchar(200) COLLATE "pg_catalog"."default",
  "description" text COLLATE "pg_catalog"."default",
  "id_z_project_status" int4,
  "start_date" date,
  "end_date" date,
  "created_by" int4,
  "modified_by" int4,
  "created_at" timestamp(6),
  "modified_at" timestamp(6),
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Table structure for task_attachments
-- ----------------------------
DROP TABLE IF EXISTS "planner"."task_attachments";
CREATE TABLE "planner"."task_attachments" (
  "id" int4 NOT NULL DEFAULT nextval('task_attachments_id_seq'::regclass),
  "id_task" int4,
  "id_z_attachment_type" int4,
  "filename" varchar(200) COLLATE "pg_catalog"."default",
  "file_type" varchar(200) COLLATE "pg_catalog"."default",
  "file_location" varchar(500) COLLATE "pg_catalog"."default",
  "description" text COLLATE "pg_catalog"."default",
  "created_by" int4,
  "modified_by" int4,
  "created_at" timestamp(6),
  "modified_at" timestamp(6),
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Table structure for task_item
-- ----------------------------
DROP TABLE IF EXISTS "planner"."task_item";
CREATE TABLE "planner"."task_item" (
  "id" int4 NOT NULL DEFAULT nextval('task_item_id_seq'::regclass),
  "id_task" int4,
  "title" varchar(200) COLLATE "pg_catalog"."default",
  "description" text COLLATE "pg_catalog"."default",
  "sort_order" int4,
  "is_completed" int4 DEFAULT 0,
  "created_by" int4,
  "modified_by" int4,
  "created_at" timestamp(6),
  "modified_at" timestamp(6),
  "is_active" int4 DEFAULT 1,
  "is_client_deploy" bool NOT NULL DEFAULT false,
  "completed_at" timestamptz(6)
)
;

-- ----------------------------
-- Table structure for task_notes
-- ----------------------------
DROP TABLE IF EXISTS "planner"."task_notes";
CREATE TABLE "planner"."task_notes" (
  "id" int4 NOT NULL DEFAULT nextval('task_notes_id_seq'::regclass),
  "id_task" int4,
  "description" text COLLATE "pg_catalog"."default",
  "completed_at" date,
  "created_by" int4,
  "modified_by" int4,
  "created_at" timestamp(6),
  "modified_at" timestamp(6),
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Table structure for tasks
-- ----------------------------
DROP TABLE IF EXISTS "planner"."tasks";
CREATE TABLE "planner"."tasks" (
  "id" int4 NOT NULL DEFAULT nextval('tasks_id_seq'::regclass),
  "id_project" int4,
  "id_parent_task" int4,
  "id_meeting" int4,
  "id_z_bucket" int4,
  "title" varchar(200) COLLATE "pg_catalog"."default",
  "description" text COLLATE "pg_catalog"."default",
  "requested_by" varchar(200) COLLATE "pg_catalog"."default",
  "requested_on" date,
  "request_reason" text COLLATE "pg_catalog"."default",
  "id_z_task_status" int4,
  "id_z_priority" int4,
  "due_date" date,
  "completed_at" date,
  "created_by" int4,
  "modified_by" int4,
  "created_at" timestamp(6),
  "modified_at" timestamp(6),
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Table structure for users
-- ----------------------------
DROP TABLE IF EXISTS "planner"."users";
CREATE TABLE "planner"."users" (
  "id" int4 NOT NULL DEFAULT nextval('users_id_seq'::regclass),
  "user_name" varchar(200) COLLATE "pg_catalog"."default",
  "password" varchar(200) COLLATE "pg_catalog"."default",
  "display_name" varchar(200) COLLATE "pg_catalog"."default",
  "email" varchar(200) COLLATE "pg_catalog"."default",
  "is_active" int4 DEFAULT 1
)
;

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "planner"."client_attachments_id_seq"
OWNED BY "planner"."client_attachments"."id";
SELECT setval('"planner"."client_attachments_id_seq"', 1, true);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "planner"."client_notes_id_seq"
OWNED BY "planner"."client_notes"."id";
SELECT setval('"planner"."client_notes_id_seq"', 1, true);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "planner"."clients_id_seq"
OWNED BY "planner"."clients"."id";
SELECT setval('"planner"."clients_id_seq"', 2, true);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "planner"."meetings_id_seq"
OWNED BY "planner"."meetings"."id";
SELECT setval('"planner"."meetings_id_seq"', 1, true);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "planner"."project_attachments_id_seq"
OWNED BY "planner"."project_attachments"."id";
SELECT setval('"planner"."project_attachments_id_seq"', 1, true);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "planner"."project_members_id_seq"
OWNED BY "planner"."project_members"."id";
SELECT setval('"planner"."project_members_id_seq"', 2, true);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
SELECT setval('"planner"."project_notes_id_seq"', 1, true);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "planner"."projects_id_seq"
OWNED BY "planner"."projects"."id";
SELECT setval('"planner"."projects_id_seq"', 2, true);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "planner"."task_attachments_id_seq"
OWNED BY "planner"."task_attachments"."id";
SELECT setval('"planner"."task_attachments_id_seq"', 1, false);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "planner"."task_item_id_seq"
OWNED BY "planner"."task_item"."id";
SELECT setval('"planner"."task_item_id_seq"', 8, true);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "planner"."task_notes_id_seq"
OWNED BY "planner"."task_notes"."id";
SELECT setval('"planner"."task_notes_id_seq"', 1, true);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "planner"."tasks_id_seq"
OWNED BY "planner"."tasks"."id";
SELECT setval('"planner"."tasks_id_seq"', 14, true);

-- ----------------------------
-- Alter sequences owned by
-- ----------------------------
ALTER SEQUENCE "planner"."users_id_seq"
OWNED BY "planner"."users"."id";
SELECT setval('"planner"."users_id_seq"', 1, true);

-- ----------------------------
-- Primary Key structure for table client_attachments
-- ----------------------------
ALTER TABLE "planner"."client_attachments" ADD CONSTRAINT "client_attachments_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Primary Key structure for table client_notes
-- ----------------------------
ALTER TABLE "planner"."client_notes" ADD CONSTRAINT "client_notes_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Primary Key structure for table clients
-- ----------------------------
ALTER TABLE "planner"."clients" ADD CONSTRAINT "clients_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Primary Key structure for table meetings
-- ----------------------------
ALTER TABLE "planner"."meetings" ADD CONSTRAINT "meetings_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Primary Key structure for table project_attachments
-- ----------------------------
ALTER TABLE "planner"."project_attachments" ADD CONSTRAINT "project_attachments_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Primary Key structure for table project_members
-- ----------------------------
ALTER TABLE "planner"."project_members" ADD CONSTRAINT "project_members_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Primary Key structure for table project_notes
-- ----------------------------
ALTER TABLE "planner"."project_notes" ADD CONSTRAINT "project_notes_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Primary Key structure for table projects
-- ----------------------------
ALTER TABLE "planner"."projects" ADD CONSTRAINT "projects_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Primary Key structure for table task_attachments
-- ----------------------------
ALTER TABLE "planner"."task_attachments" ADD CONSTRAINT "task_attachments_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Indexes structure for table task_item
-- ----------------------------
CREATE UNIQUE INDEX "task_item_one_client_deploy" ON "planner"."task_item" USING btree (
  "id_task" "pg_catalog"."int4_ops" ASC NULLS LAST
) WHERE is_client_deploy AND is_active = 1;

-- ----------------------------
-- Primary Key structure for table task_item
-- ----------------------------
ALTER TABLE "planner"."task_item" ADD CONSTRAINT "task_item_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Primary Key structure for table task_notes
-- ----------------------------
ALTER TABLE "planner"."task_notes" ADD CONSTRAINT "task_notes_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Primary Key structure for table tasks
-- ----------------------------
ALTER TABLE "planner"."tasks" ADD CONSTRAINT "tasks_pkey" PRIMARY KEY ("id");

-- ----------------------------
-- Primary Key structure for table users
-- ----------------------------
ALTER TABLE "planner"."users" ADD CONSTRAINT "users_pkey" PRIMARY KEY ("id");
