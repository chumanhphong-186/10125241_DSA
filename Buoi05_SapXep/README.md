
## Xác định input/output
input : [5,2,4,1,6]
output:[1,2,4,5,6]
## Xác định giải thuật
- Giải thuật : Selection sort
## Viết mã giả
- Mã giả :
	 Lặp với i từ 0 đến n-2 
		min <- i
		lặp với j từ i +1 đến n-1
			nếu a[j] < a[min] thì min <- j
		nếu min != i thì
		 đổi a[i] <- a[min]
## Viết demo cho 1 array ít nhất 5 phần tử.
- demo arr 5 pt : [5,2,4,1,6]
## Viết mã chạy được chương trình
- Mã :
     for ( int i = 0 ; i < arr.Lenght-1;i++)
	{
		int min = arr[0];
		for( int j = i +1;j< arr.Lenght;j++)
		{
			if (a[j] < min )
				{ min = j; }
		}
		if ( min != i )
		{ a[i] = min ;
		  a[i] = a[j] ;
		  a[j] = min ;
		}

- 
		
	

