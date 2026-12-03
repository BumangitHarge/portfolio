
-- =============================================
-- PORTFOLIO DATABASE SEED DATA
-- =============================================

BEGIN;

-- =============================================
-- INSERT COURSES
-- =============================================

INSERT INTO portfolio.course
    (course_code, course_name)
VALUES
    ('ALGCOM1', 'Algorithm and Complexity'),
    ('DBMWEB1', 'Database Management and Web Systems'),
    ('DITRUC1', 'Discrete Structures 1'),
    ('DITRUC2', 'Discrete Structures 2'),
    ('DSALGO1', 'Data Structures and Algorithm'),
    ('EMTECH1', 'Emerging Technologies'),
    ('HUMCOM1', 'Human Computer Interaction'),
    ('INASSE1', 'Information Assurance and Security'),
    ('INTRCS1', 'Introduction to Computing Systems'),
    ('PROGIT1', 'Computer Programming 1'),
    ('PROGIT2', 'Object-Oriented Programming'),
    ('SOPRAC1', 'Social Issues and Professional Practice')

ON CONFLICT (course_code)
DO UPDATE SET
    course_name = EXCLUDED.course_name;


-- =============================================
-- INSERT PROJECTS
-- =============================================

-- Project 1: Library Management System

INSERT INTO portfolio.project
    (course_id, project_name)
SELECT
    course_id,
    'Library Management System'
FROM portfolio.course
WHERE course_code = 'DBMWEB1'
AND NOT EXISTS (
    SELECT 1
    FROM portfolio.project
    WHERE project_name = 'Library Management System'
      AND course_id = portfolio.course.course_id
);


-- Project 2: HB Computers

INSERT INTO portfolio.project
    (course_id, project_name)
SELECT
    course_id,
    'HB Computers'
FROM portfolio.course
WHERE course_code = 'HUMCOM1'
AND NOT EXISTS (
    SELECT 1
    FROM portfolio.project
    WHERE project_name = 'HB Computers'
      AND course_id = portfolio.course.course_id
);


COMMIT;
