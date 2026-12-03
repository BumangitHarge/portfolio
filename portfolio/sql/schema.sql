
-- =============================================
-- PORTFOLIO DATABASE
-- University of Baguio
-- =============================================

-- Create the portfolio schema.
CREATE SCHEMA IF NOT EXISTS portfolio;


-- =============================================
-- TABLE 1: COURSE
-- Stores the courses taken by the student.
-- =============================================

CREATE TABLE portfolio.course (
    course_id BIGINT GENERATED ALWAYS AS IDENTITY,

    course_code VARCHAR(20) NOT NULL,
    course_name VARCHAR(120) NOT NULL,
    description TEXT,

    CONSTRAINT pk_course
        PRIMARY KEY (course_id),

    CONSTRAINT uq_course_code
        UNIQUE (course_code),

    CONSTRAINT chk_course_code
        CHECK (course_code ~ '^[A-Z0-9]+$'),

    CONSTRAINT chk_course_name
        CHECK (LENGTH(TRIM(course_name)) > 0)
);


-- =============================================
-- TABLE 2: PROJECT
-- Stores projects made under each course.
-- =============================================

CREATE TABLE portfolio.project (
    project_id BIGINT GENERATED ALWAYS AS IDENTITY,

    course_id BIGINT NOT NULL,
    project_name VARCHAR(150) NOT NULL,
    description TEXT,
    video_url VARCHAR(2048),
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT pk_project
        PRIMARY KEY (project_id),

    CONSTRAINT fk_project_course
        FOREIGN KEY (course_id)
        REFERENCES portfolio.course (course_id)
        ON DELETE RESTRICT,

    CONSTRAINT chk_project_name
        CHECK (LENGTH(TRIM(project_name)) > 0),

    CONSTRAINT chk_project_video_url
        CHECK (
            video_url IS NULL
            OR video_url ~* '^https?://[^[:space:]]+$'
        )
);


-- =============================================
-- TABLE 3: PROJECT_IMAGE
-- Stores multiple image URLs for each project.
-- =============================================

CREATE TABLE portfolio.project_image (
    image_id BIGINT GENERATED ALWAYS AS IDENTITY,

    project_id BIGINT NOT NULL,
    image_url VARCHAR(2048) NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT pk_project_image
        PRIMARY KEY (image_id),

    CONSTRAINT fk_project_image_project
        FOREIGN KEY (project_id)
        REFERENCES portfolio.project (project_id)
        ON DELETE CASCADE,

    CONSTRAINT uq_project_image_url
        UNIQUE (project_id, image_url),

    CONSTRAINT chk_project_image_url
        CHECK (image_url ~* '^https?://[^[:space:]]+$')
);
