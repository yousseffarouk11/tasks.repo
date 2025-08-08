// let a=5;
// let b=10;
// console.log("a="+b+"b="+a);
////////2
// let numbers = [4, 9, 2, 7, 5];
// let maxNumber = Math.max(...numbers);
// console.log("The maximum number is:", maxNumber);
////////3
//  let str = "JavaScript is awesome";
//  let vowel_counter=0
//  for(let i=0; i<str.length;++i)
// if(str[i].match(/[aeiou]/i)){
//     vowel_counter++
// }


// console.log("num of vowels is"+vowel_counter)


////////4
// function isPrime(num) {
//   if (num < 2) return false;
//   for (let i = 2; i < num; i++) {
//     if (num % i === 0) return false;
//   }
//   return true;
// }

// console.log(isPrime(7));  
// console.log(isPrime(10)); 


////////5
let sstr="hello";
console.log(sstr.split("").reverse());
 
///////////6
let sum=0
let arr = [1, 2, 3, 2, 4, 1, 5];
for(let i=0; i<arr.length;i++){if(arr[i]%2==0){
 sum += arr[i];

}


}
console.log("Sum of even numbers: " + sum);

////////7
let arrr = [1, 2, 3, 2, 4, 1, 5];
let uniqueArrr = [...new Set(arr)];

console.log(uniqueArrr);  // [1, 2, 3, 4, 5]


////////9
function factorial(n) {
    let result = 1;
    for(let i = 1; i <= n; i++) {
        result *= i;
    }
    return result;
}

console.log(factorial(5));  
console.log(factorial(0));  
//////10
let car = {
    brand: "Toyota",
    model: "Corolla",
    year: 2020,
    color: "blue"
};

for (let key in car) {
    console.log(key + ": " + car[key]);
}





