create  table customer( ID_customer int primary key,
                        customer_name varchar(50) ,
                         email varchar(100)
						);


create table customer_phone( customer_id int ,
                             phone varchar(20),
							 primary key(customer_id, phone),
							 foreign key (customer_id) references customer(ID_customer)
							 );
                            

create  table order_ ( order_ID int primary key,
                       order_date date ,
					   customer_ID int,
					   foreign key (customer_ID) references customer (ID_customer)
					   );



create table product(product_id int primary key,
                     product_name varchar(50) ,
					 product_price decimal,
					 stock_quantity int
					 );


create table order_cards ( order_card_id  int  ,
                           order_id int,
						   product_id int,
						   quantity int,
						   unit_price decimal,
						   primary key (order_id , product_id,order_card_id),
						   foreign key (order_id) references order_ (order_ID),
						   foreign key (product_id) references product(product_id)
						   );

                          

CREATE FUNCTION get_order_total (@order_id INT)
RETURNS DECIMAL(10,2)
AS
BEGIN

DECLARE @total DECIMAL(10,2)

SELECT @total = ISNULL(SUM(quantity * unit_price),0)
FROM order_cards
WHERE order_id = @order_id

RETURN @total

END
                          
--SELECT dbo.get_order_total(@order_id)


INSERT INTO product (product_id, product_name, product_price, stock_quantity)
VALUES
(1,'Learn To Say No',50,3),
(2,'Rich Dad PoorDad',75,1),
(3,'Debugging Rules',99,5),
(4,'Secret Habits',15,8),
(5,'Problem Solving Roadmaps',55,41);


SELECT * FROM product;