use ninjalink
go
--///TABLES///--
create table subscription
(
	id UNIQUEIDENTIFIER unique DEFAULT NEWID(),
	name varchar(100) not null,
	status integer not null default 1,
	--Auditoria
	created_at datetime default CURRENT_TIMESTAMP not null,
	created_by varchar(25) null,
	updated_at datetime null,
	updated_by varchar(25) null,
	delete_at datetime null
)
go
create table company
(
	id UNIQUEIDENTIFIER unique DEFAULT NEWID(),
	name varchar(100) not null,
	ruc varchar(25) not null,
	description varchar(max) not null,
	domain varchar(max) not null,
	status integer not null default 1,
	--Auditoria
	created_at datetime default CURRENT_TIMESTAMP not null,
	created_by varchar(25) null,
	updated_at datetime null,
	updated_by varchar(25) null,
	delete_at datetime null
)
go
create table typeuser
(
	id UNIQUEIDENTIFIER unique DEFAULT NEWID(),
	name varchar(20),
	status integer not null default 1,
	--Auditoria
	created_at datetime default CURRENT_TIMESTAMP not null,
	created_by varchar(25) null,
	updated_at datetime null,
	updated_by varchar(25) null,
	delete_at datetime null
)
go
create table users
(
	id UNIQUEIDENTIFIER unique DEFAULT NEWID(),
	id_type UNIQUEIDENTIFIER not null,
	id_company UNIQUEIDENTIFIER null,
	name varchar(25) not null,
	lastname varchar(25) not null,
	nickname varchar(50) not null,
	email varchar(75) not null,
	password varchar(25) not null,
	nacionality varchar(25) not null,
	id_subscription UNIQUEIDENTIFIER null,
	subscription_date_register datetime null,
	subscription_expiration datetime null,
	status integer not null default 1,
	--Auditoria
	created_at datetime default CURRENT_TIMESTAMP not null,
	created_by varchar(25) null,
	updated_at datetime null,
	updated_by varchar(25) null,
	delete_at datetime null,
	FOREIGN KEY(id_type) REFERENCES typeuser(id),
	FOREIGN KEY(id_subscription) REFERENCES subscription(id),
)
go
create table historysubscription
(
	id UNIQUEIDENTIFIER unique DEFAULT NEWID(),
	user_id UNIQUEIDENTIFIER not null,
	id_subscription UNIQUEIDENTIFIER null,
	subscription_date_register datetime null,
	subscription_expiration datetime not null,
	status integer not null default 1,
	--Auditoria
	created_at datetime default CURRENT_TIMESTAMP not null,
	created_by varchar(25) null,
	updated_at datetime null,
	updated_by varchar(25) null,
	delete_at datetime null,
	FOREIGN KEY(user_id) REFERENCES users(id),
	FOREIGN KEY(id_subscription) REFERENCES subscription(id),
)
create table link
(
	id UNIQUEIDENTIFIER unique DEFAULT NEWID(),
	urlredirect varchar(max) not null,
	in_use integer not null default 0,
	status integer not null default 1,
	--Auditoria
	created_at datetime default CURRENT_TIMESTAMP not null,
	created_by varchar(25) null,
	updated_at datetime null,
	updated_by varchar(25) null,
	delete_at datetime null,
)
go
create table redirectlink
(
	id UNIQUEIDENTIFIER DEFAULT NEWID(),
	user_id UNIQUEIDENTIFIER not null,--*
	urldestination varchar(max) not null,--*
	link_id UNIQUEIDENTIFIER not null,--*
	expires_on datetime null,
	status integer not null default 1,
	score integer not null default 0,
	--Auditoria
	created_at datetime default CURRENT_TIMESTAMP not null,
	created_by varchar(25) null,
	updated_at datetime null,
	updated_by varchar(25) null,
	delete_at datetime null,
	FOREIGN KEY(user_id) REFERENCES users(id),
	FOREIGN KEY(link_id) REFERENCES link(id),
)
go
--///PROCEDURES///--
CREATE or alter PROCEDURE sp_getCutLink
@urldestination varchar(max) = NULL,@userid UNIQUEIDENTIFIER = NULL,@expires_on datetime = NULL
AS
BEGIN
	DECLARE @STRID UNIQUEIDENTIFIER;
	SELECT TOP 1 
		@STRID=CAST(CAST(id AS BINARY) AS UNIQUEIDENTIFIER)		
	FROM link WHERE in_use = 0 and status = 1;
	IF (@STRID is not null)
	BEGIN
		DECLARE @idgenerate UNIQUEIDENTIFIER = NEWID();

		INSERT INTO redirectlink
		(id,user_id,urldestination,link_id,expires_on)
		values (@idgenerate,@userid,@urldestination,@STRID,@expires_on);
		update link
		set in_use = 1
		where id = @STRID;

		SELECT TOP 1
		r.id 'id',
		r.urldestination 'link',
		l.urlredirect 'curtlink'
		from redirectlink r
		inner join link l on l.id = r.link_id
		where r.id = @idgenerate
	END
END
GO
