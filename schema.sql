--Таблица Refresh
CREATE TABLE refresh_tokens (
    id SERIAL PRIMARY KEY,
    value CHARACTER VARYING(500) UNIQUE NOT NULL,
    expires TIMESTAMP NOT NULL
);

--Таблица пользователей
CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    name CHARACTER VARYING(300) NOT NULL,
    password_hash CHARACTER VARYING(500) NOT NULL,
    email CHARACTER VARYING(300) UNIQUE NOT NULL,
    refresh_tokens_id INT REFERENCES refresh_tokens(id)
);

--Таблица пола
CREATE TABLE genders (
    id SERIAL PRIMARY KEY,
    name CHARACTER VARYING(300) UNIQUE NOT NULL  
);

--Таблица инф о питомце
CREATE TABLE pet_info (
    id SERIAL PRIMARY KEY,
    when_born TIMESTAMP NOT NULL,
    name CHARACTER VARYING(300) UNIQUE NOT NULL,
    morph CHARACTER VARYING(500) NOT NULL,
    species CHARACTER VARYING(300) NOT NULL,
    age FLOAT NOT NULL,
    genders_id INT REFERENCES genders(id)
);

--Таблица карточки питомца
CREATE TABLE pet_cards (
    id SERIAL PRIMARY KEY,
    created TIMESTAMP NOT NULL,
    last_feed TIMESTAMP NULL,
    last_shift TIMESTAMP NULL,
    users_id INT REFERENCES users(id),
    pet_info_id INT REFERENCES pet_info(id)
);

--Таблица для статей в Wiki
CREATE TABLE snake_type_info (
    id SERIAL PRIMARY KEY,
    name CHARACTER(150) UNIQUE NOT NULL,
    shift_info CHARACTER NOT NULL,
    feed_info CHARACTER NOT NULL,
    about_info CHARACTER NOT NULL,
    img_url CHARACTER VARYING(300) NOT NULL
);