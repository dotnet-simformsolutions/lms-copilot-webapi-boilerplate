-- Insert sample data for Courses
INSERT INTO [Courses] ([Name], [Description]) VALUES
(N'Introduction to Programming', N'Learn the basics of programming.'),
(N'Advanced Databases', N'Deep dive into relational and NoSQL databases.');

-- Insert sample data for Users
INSERT INTO [Users] ([Username], [PasswordHash], [Role]) VALUES
(N'admin', N'adminhash', N'Admin'),
(N'student1', N'student1hash', N'Student');

-- Insert sample data for Quizzes (assuming Course IDs 1 and 2)
INSERT INTO [Quizzes] ([Title], [CourseId]) VALUES
(N'Programming Basics Quiz', 1),
(N'Database Theory Quiz', 2);
