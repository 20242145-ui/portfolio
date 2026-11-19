
INSERT INTO portfolio.course (course_code, course_name, description)
VALUES
('DBMWEB1', 'Database Management and Web Systems', 'Database design, SQL, and web application development.'),
('HUMCOM1', 'Human Computer Interaction', 'User interface design and human-computer interaction.'),
('CMPTRB1', 'Computer Basics', 'Fundamental concepts of computer systems.');

INSERT INTO portfolio.project (course_id, title, description, category, project_url)
VALUES
(
    (SELECT course_id FROM portfolio.course WHERE course_code = 'DBMWEB1'),
    'Activity 10 - Notes Management',
    'A notes management feature developed using ASP.NET Core MVC and Supabase.',
    'Laboratory',
    NULL
),
(
    (SELECT course_id FROM portfolio.course WHERE course_code = 'DBMWEB1'),
    'Activity 11 - Loan Management',
    'A library loan management activity involving database operations.',
    'Laboratory',
    NULL
),
(
    (SELECT course_id FROM portfolio.course WHERE course_code = 'DBMWEB1'),
    'Portfolio Website',
    'A personal academic portfolio website.',
    'Final Project',
    NULL
),
(
    (SELECT course_id FROM portfolio.course WHERE course_code = 'HUMCOM1'),
    'UI Design Activity',
    'A user interface design activity.',
    'Activity',
    NULL
);

INSERT INTO portfolio.project_image (project_id, image_url)
VALUES
(
    (SELECT project_id FROM portfolio.project WHERE title = 'Activity 10 - Notes Management'),
    'https://example.com/activity10-1.png'
),
(
    (SELECT project_id FROM portfolio.project WHERE title = 'Activity 10 - Notes Management'),
    'https://example.com/activity10-2.png'
),
(
    (SELECT project_id FROM portfolio.project WHERE title = 'Activity 11 - Loan Management'),
    'https://example.com/activity11-1.png'
);
