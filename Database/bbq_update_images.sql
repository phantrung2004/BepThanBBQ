-- Cap nhat anh dai dien mon an mau; khong xoa du lieu.
USE [BepThanBBQDb];
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
UPDATE dbo.Dishes SET ImageUrl = N'/images/dishes/dish-beef-01.jpg' WHERE Name = N'Ba Chỉ Bò Mỹ Sốt Mắm Nhĩ' AND ImageUrl = N'/images/dishes/dish-beef.jpg';
UPDATE dbo.Dishes SET ImageUrl = N'/images/dishes/dish-beef-02.jpg' WHERE Name = N'Dẻ Sườn Bò Úc Nướng Sả Ớt' AND ImageUrl = N'/images/dishes/dish-beef.jpg';
UPDATE dbo.Dishes SET ImageUrl = N'/images/dishes/dish-pork-04.jpg' WHERE Name = N'Sườn Non Heo Nướng Mật Ong Rừng' AND ImageUrl = N'/images/dishes/dish-pork.jpg';
UPDATE dbo.Dishes SET ImageUrl = N'/images/dishes/dish-pork-05.jpg' WHERE Name = N'Ba Chỉ Heo Giòn Bì Chẩm Chéo' AND ImageUrl = N'/images/dishes/dish-pork.jpg';
UPDATE dbo.Dishes SET ImageUrl = N'/images/dishes/dish-seafood-07.jpg' WHERE Name = N'Tôm Sú Biển Nướng Muối Ớt Xanh' AND ImageUrl = N'/images/dishes/dish-seafood.jpg';
UPDATE dbo.Dishes SET ImageUrl = N'/images/dishes/dish-seafood-09.jpg' WHERE Name = N'Hàu Sữa Nướng Mỡ Hành Phô Mai' AND ImageUrl = N'/images/dishes/dish-seafood.jpg';
UPDATE dbo.Dishes SET ImageUrl = N'/images/dishes/dish-combo-11.jpg' WHERE Name = N'Combo Sum Vầy Gia Đình 4 Người' AND ImageUrl = N'/images/dishes/dish-combo.jpg';
UPDATE dbo.Dishes SET ImageUrl = N'/images/dishes/dish-combo-12.jpg' WHERE Name = N'Combo Đại Tiệc Bếp Than 6 Người' AND ImageUrl = N'/images/dishes/dish-combo.jpg';
UPDATE dbo.Dishes SET ImageUrl = N'/images/dishes/dish-hotpot-13.jpg' WHERE Name = N'Lẩu Riêu Cua Bắp Bò Thanh Ngọt' AND ImageUrl = N'/images/dishes/dish-hotpot.jpg';
UPDATE dbo.Dishes SET ImageUrl = N'/images/dishes/dish-hotpot-14.jpg' WHERE Name = N'Lẩu Thái Tomyum Hải Sản' AND ImageUrl = N'/images/dishes/dish-hotpot.jpg';
UPDATE dbo.Dishes SET ImageUrl = N'/images/dishes/dish-salad-16.jpg' WHERE Name = N'Gỏi Xoài Tôm Khô Hải Sản' AND ImageUrl = N'/images/dishes/dish-salad.jpg';
UPDATE dbo.Dishes SET ImageUrl = N'/images/dishes/dish-salad-17.jpg' WHERE Name = N'Salad Rau Mầm Trộn Sốt Mè Rang' AND ImageUrl = N'/images/dishes/dish-salad.jpg';
UPDATE dbo.Dishes SET ImageUrl = N'/images/dishes/dish-drink-20.jpg' WHERE Name = N'Nước Mơ Ngâm Muối Đá Lạnh' AND ImageUrl = N'/images/dishes/dish-drink.jpg';
UPDATE dbo.Dishes SET ImageUrl = N'/images/dishes/dish-drink-21.jpg' WHERE Name = N'Chè Khúc Bạch Hạnh Nhân Nhãn Nhục' AND ImageUrl = N'/images/dishes/dish-drink.jpg';
COMMIT TRANSACTION;
GO
