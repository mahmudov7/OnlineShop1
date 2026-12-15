-- Run once in PostgreSQL:  createdb -U postgres OnlineShop
-- then: psql -U postgres -d OnlineShop -f Database/init.sql

create table if not exists categories (
    id   integer generated always as identity primary key,
    name varchar(100) not null
);

create table if not exists products (
    id         integer generated always as identity primary key,
    name       varchar(200)  not null,
    price      numeric(18,2) not null check (price >= 0),
    categoryid integer       not null references categories(id)
);
