-- Insert Users
INSERT INTO Users (Name, Password) VALUES
('Alice', 'password123'),
('Bob', 'password123'),
('Charlie', 'password123');

-- Insert Groups
INSERT INTO Groups (Name, CreatedOn, CreatedBy) VALUES
('Trip to Goa', GETDATE(), 1),
('Office Party', GETDATE(), 2);

-- Insert Group-User mapping (Assuming GroupUser table exists for many-to-many)
INSERT INTO GroupUser (GroupsID, UsersID) VALUES
(1, 1),
(1, 2),
(1, 3),
(2, 2),
(2, 3);

-- Insert Expenses
INSERT INTO Expenses (Description, UserId, TotalAmount, Type, GroupId) VALUES
('Hotel Booking', 1, 3000, 0, 1),  -- Type: EXPENSE_TYPE enum index (e.g., 0 = EQUAL)
('Snacks & Drinks', 2, 1500, 1, 2); -- Type: 1 = EXACT or another enum variant

-- Insert UserExpenses
INSERT INTO UserExpenses (UserId, ExpenseId, Amount, ExpenseType) VALUES
(1, 1, 1000, 1),  -- ExpenseType: 1 = PAID
(2, 1, 1000, 0),  -- 0 = OWES
(3, 1, 1000, 0),
(2, 2, 1500, 1),
(3, 2, 0, 0);  -- Bob paid all, Charlie owes

