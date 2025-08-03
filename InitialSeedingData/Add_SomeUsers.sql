Insert into users(Name , Password)
values 
('Mohit', 'password' ),
('Ayush', 'password' ),
('Naman', 'password' ); 



Insert into Groups(Name , CreatedOn, CreatedBy) values
('GOA', '10-12-2025' , 1),
('APNA-FLAT','11-12-2025' ,2 ),
('RANDOM-KHARCHE', '12-12-2025', 1);



Insert into Expenses(TotalAmount, Description, Type, UserId, GroupId) values 
(500, 'Goa-Food', 0 , 1, 1),
(1000, 'Goa-Travel', 0, 1, 1),
(1500, 'Flat ka khana', 0 , 2, 2),
(1000, 'Random-spends', 0 , 2, 3);


insert into UserExpenses(Amount ,ExpenseType , ExpenseId, UserId)
values
(500, 0 , 1 , 1),
(500 , 1 , 1 , 2),
(500 , 0, 2 , 1),
(500 , 0 , 2 , 2),
(1000 , 1 , 2 , 3);

update UserExpenses
set amount = amount * -1
where id IN (2 , 5);