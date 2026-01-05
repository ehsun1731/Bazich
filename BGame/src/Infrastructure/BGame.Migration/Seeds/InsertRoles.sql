SET
IDENTITY_INSERT Roles ON;

INSERT INTO Roles (Id, Title)
VALUES (1, 'SuperAdmin'),
       (2, 'Gamer'),
       (3, 'Gamenet'),
       (4, 'Staff');

SET
IDENTITY_INSERT Roles OFF;