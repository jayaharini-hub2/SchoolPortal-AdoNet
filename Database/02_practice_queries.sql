/* =====================================================================
   Practice queries for the "Joins & Subqueries" concept.
   Run these in SSMS AFTER you have registered a few users and
   added some courses through the app.
   ===================================================================== */
USE SchoolPortalDb;
GO

-- 1. INNER JOIN: every course with the teacher who created it
SELECT c.Code, c.Title, c.Credits, u.Name AS Teacher
FROM dbo.Courses c
INNER JOIN dbo.Users u ON u.Id = c.CreatedByUserId;

-- 2. LEFT JOIN + GROUP BY: every teacher and how many courses they created (0 included)
SELECT u.Name, COUNT(c.Id) AS CourseCount
FROM dbo.Users u
LEFT JOIN dbo.Courses c ON c.CreatedByUserId = u.Id
WHERE u.Designation = 'Teacher'
GROUP BY u.Name;

-- 3. Subquery: courses with more credits than the average
SELECT Code, Title, Credits
FROM dbo.Courses
WHERE Credits > (SELECT AVG(CAST(Credits AS DECIMAL(5,2))) FROM dbo.Courses);

-- 4. Subquery with IN: teachers who have created at least one course
SELECT Name, Email
FROM dbo.Users
WHERE Id IN (SELECT DISTINCT CreatedByUserId FROM dbo.Courses);

-- 5. Check that passwords are stored hashed (you should see $2a$/$2b$... not the real password)
SELECT Email, Designation, LEFT(PasswordHash, 20) + '...' AS HashPreview
FROM dbo.Users;
