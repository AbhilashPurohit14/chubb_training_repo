let numbers = [1,23,22,45,60,0]
for(let i = 0; i<numbers.length; i++){
    if(numbers[i]%2 == 0){
        console.log(numbers[i]+" is even");
    }else{
        console.log(numbers[i]+" is odd");
    }
}