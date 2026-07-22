using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyCalculator //  یک فضای بزرگ ایجاد میکنم تا همه کدای مربوط به ماشین حساب رو داخلش بنویسم
{

    // partial: نشان میدهد که این کلاس چند تکه است و تکه دیگر در فایل دیزاینر میباشد
    public partial class Form1 : Form // یک کلاس میسازیم  به نام فرم 1 که تمام امکانات یک فرم معمولی را دارد و از ان ارث میبرد
    {
        // متغیر های سراسری
        double currentNumber = 0; // عدد فعلی که صفحه نمایش نشون میده
        double storedNumber = 0; // عدد ذخیره شده یا به عبارتی عدد اول قبل از زدن عملگر یعنی وقتی کاربر عملگر رو زد عدد کارنت نامبر اینجا ذخیره میشه
        string currentOperator = ""; // عملگری که کاربر انتخاب میکند را نگه میدارد
        bool isNewNumber = true; // آیا عدد جدید است؟ یک چراغ راهنما که میگوید عدد بعدی باید جایگزین شود یا به عدد قبلی اضافه شود؟
        bool isError = false; // آیا خطایی رخ داده است؟ مثل تقسیم بر صفر؟ در واقع  اگر کاربر کار غیرمجازی کرد این چراغ روشن میشود و جلوی محاسبات بعدی را میگیرد

        // ارایه برای ذخیره نتایج تابع بازگشتی فاکتوریل
        double[] factorialCache = new double[171]; // از 0 تا 170

        //برای توان
        bool isPowerMode = false; //حالت توان غیر فعال است یا فعال
        double powerBase = 0; // پایه توان را نگه میدارد

        public Form1() // این سازنده کلاس یا همون کانسترکتور هست یعنی وقتی برنامه اجرا میشود این کدها خودکار اجرا میشوند
        {
            InitializeComponent(); // تابع مخفی ای که ویژوال استودیو خودش ساخته را صدا بزن
            // این تابع همه دکمه ها و تکست باکس هایی که در دیزاینر طراحی کردیم رو میسازه
            // تابع بالا در فایل دیزاینر است و نباید دستکاری شود

            // اتصال دکمه‌های اعداد
            btn0.Click += (s, e) => addDigit("0"); // s: sender , e: event args هر اسم دیگه هم میتونی بزاری
            // .Click یعنی رویداد کلیک یا به عبارتی وقتی که کاربر روی دکمه کلیک میکند
            // += : یعنی به مجموعه رویداد های این دکمه اصافه کن
            // (s, e) : یک تابع کوچک و ناشناس
            // => : یعنی برو به سمت... 
            // یعنی یک تابع با دو پارامتر بساز که کارش این است که...
            // addDigit("0") تابعی است که باید با پارامتر صفر اجرا شود
            btn1.Click += (s, e) => addDigit("1");
            btn2.Click += (s, e) => addDigit("2");
            btn3.Click += (s, e) => addDigit("3");
            btn4.Click += (s, e) => addDigit("4");
            btn5.Click += (s, e) => addDigit("5");
            btn6.Click += (s, e) => addDigit("6");
            btn7.Click += (s, e) => addDigit("7");
            btn8.Click += (s, e) => addDigit("8");
            btn9.Click += (s, e) => addDigit("9");
            btnDot.Click += (s, e) =>
            {
                if (!txtDisplay.Text.Contains(".")) // اگر روی نمایشگر نقطه نبود
                    addDigit("."); // یعنی یه تابع بساز که اگر نقطه نبود، نقطه را اضافه کند و این تابع را به رویداد کلیک دکمه نقطه بچسبان
            };

            // عملگرها
            btnPlus.Click += (s, e) => setOperator("+");
            btnMinus.Click += (s, e) => setOperator("-");
            btnMultiply.Click += (s, e) => setOperator("×");
            btnDivide.Click += (s, e) => setOperator("÷");
            btnMod.Click += (s, e) => setOperator("mod");

            // مساوی
            btnEqual.Click += (s, e) => calculate();

            // پاک کردن
            btnClear.Click += (s, e) => clearAll();

            // بک اسپیس
            btnBackspace.Click += (s, e) => backSpace();

            // دکمه‌های ویژه
            btnSign.Click += (s, e) => toggleSign();
            btnSquare.Click += (s, e) => square();
            btnSqrt.Click += (s, e) => squareRoot();
            btnAbs.Click += (s, e) => absolute();
            btnFactorial.Click += (s, e) => factorial();
            btnLog.Click += (s, e) => logarithm();
            btnLn.Click += (s, e) => naturalLogarithm();
            btnReciprocal.Click += (s, e) => reciprocal();
            btnPower.Click += (s, e) => setPower();

        }






        // توابع برای عملیات ریاضی
        private void addDigit(string digit) // این تابع یک ورودی از نوع متن میگیرد که همان رقمیست که کاربر وارد کرده
        {
            if (isError)
            {
                clearAll();
            }
        
            if (isNewNumber) // اگر رقم ورودی این تابع عدد جدید هست
            {
                txtDisplay.Text = digit; // اون رقم جدید رو توی دیسپلی نمایش بده یا به عبارتی مقدار داخل دیسپلی رو با رقم جدید جایگزین کن
                isNewNumber = false; // دیگه عدد جدید رو خاموش کن از این به بعد ارقام به همین عدد اضافه میشوند
            }
            else // اگر عدد جدید نیست  و در حال سخت عدد هستی یعنی کاربر قبلا عددی را شروع کرده و دارد ان را ادامه میدهد
            {
                if (txtDisplay.Text == "0" && digit != ".") // اگر صفحه 0 است و رقم جدید 0 نیست ، در واقع دات برای اینه که اگر کاربر دات وارد کرد نباید صفر رو حذف کنی بلکه باید به صفر اضافش کنی چون عدد اعشاری ساخته میشه
                    txtDisplay.Text = digit; // رقم جدید را جایگزین صفر کن توی نمایشگر
                else
                    txtDisplay.Text += digit; // در بقیه موارد بیا رقم جدید را به انتهای عدد فعلی اضافه کن 
            }
            if (txtDisplay.Text == ".") currentNumber = 0;
            else currentNumber = double.Parse(txtDisplay.Text); //متنی که در صفحه نمایش هست رو بگیر تبدیل به عدد اعشاری کن و در متغیر کارنت نامبر ذخیره کن
            updateStatusLabel(); // این تابع رو صدا بزن تا لیبل زیر نمایشگر رو بروزرسانی کنه
        }

        private void setOperator(string op) // این تابع یک ورودی از نوع متن میگیرد که همان عملگری است که کاربر وارد کرده
        {
            if (isError) return; // مثل قبل

            if (isPowerMode)
            {
                calculate();
            }

            if (currentOperator != "" && !isNewNumber) // اگر قبلا عملگری انتخاب شده باشه و اگر عدد جدید فعال نباشه
            {
                calculate();
                // یعنی چی؟
                // یعنی فرض کن کاربر عدد دوم را کامل وارد کرده و دیگه چراغ عدد جدید خاموش شده
                // بعد دوباره میاد عملگر میزنه تا عدد سوم هم بنویسه
                // در این حالت اول تابع کلکیولیت اجرا میشود و محاسبات مربوط به عملگر قبل را انجام میدهد
                // بعد ادامه میدهد
            }

            storedNumber = currentNumber; // عددی که الان در صفحه نمایش است را ذخیره کن
            currentOperator = op; // عملگری که کاربر زده رو ذخیره کن تا در کلکیولیت استفاده شود
            isNewNumber = true; // چراغ عدد جدید فعال شد کاربر میتواند عدد جدید وارد کند
            updateStatusLabel(); // بروزرسانی لیبل وضعیت
        }

        private void calculate() // هیچ ورودی ای نیاز ندارد و همه چیز را از متغیر های سراسری میخواند و محاسبه را انجام میدهد
        {
            if (isError) return; // مشابه قبل

            if (isPowerMode) currentOperator = "^"; // اگر در حالت توان هستیم عملگر را توان قرار بده

            if (currentOperator == "") return; // اگر کاربر هیچ عملگری انتخاب نکرده از تابع خارج شو مثلا 5 وارد کرده بعد مساوی رو زده، هیچ کاری انجام نده

           

            double result = 0; // نتیجه محاسبات اینجا ذخیره میشود
            bool valid = true; // فعلا محاسبه بدون خطا انجام شده است

            switch (currentOperator)
            {
                case "+":
                    result = storedNumber + currentNumber;
                    break; // یعنی کار این کیس تمام شد و از سوییچ خارج شو
                case "-":
                    result = storedNumber - currentNumber;
                    break;
                case "×":
                    result = storedNumber * currentNumber;
                    break;
                case "÷":
                    if (currentNumber == 0) // اگر عدد دوم در تقسیم صفر بود
                    {
                        txtDisplay.Text = "خطا"; // در صفحه نمایش خطا نشان بده
                        lblStatus.Text = "تقسیم بر صفر غیر مجاز است"; // در لیبل وضعیت هم دلیل خطا رو بگو
                        isError = true; // چراغ خطا را روشن کن
                        disableAllExceptNumbersAndClear(); // دکمه های عملیاتی را غیر فعال کن
                        valid = false; // نشان بده محاسبه خطا داشته و ناموفق بوده
                    }
                    else // اگر عدد دوم صفر نبود
                        result = storedNumber / currentNumber; // تقسیم رو انجام بده
                    break;
                case "mod":
                    if (currentNumber == 0) // اگر مقسوم علیه صفر باشد
                    {
                        txtDisplay.Text = "خطا"; // در صفحه نمایش خطا نشان بده
                        lblStatus.Text = "باقی مانده بر صفر  غیر مجاز است "; // در لیبل وضعیت هم دلیل خطا رو بگو چون مقسوم علیه نمیتونه صفر باشه
                        isError = true; // چراغ خطا را روشن کن
                        disableAllExceptNumbersAndClear(); // دکمه های عملیاتی را غیر فعال کن
                        valid = false; // نشان بده محاسبه خطا داشته و ناموفق بوده
                    }
                    else
                        result = storedNumber % currentNumber;
                    break;
                case "^": //بر ای توان
                    result = Math.Pow(powerBase, currentNumber);
                    break;
                default: // اگر هیچ یک از عملگر های تعریف شده نباشد
                    txtDisplay.Text = "خطا"; // در صفحه نمایش خطا نشان بده
                    lblStatus.Text = "عملگر نامعتبر"; // در لیبل وضعیت هم دلیل خطا رو بگو
                    isError = true; // چراغ خطا را روشن کن
                    disableAllExceptNumbersAndClear(); // دکمه های عملیاتی را غیر فعال کن
                    valid = false; // نشان بده محاسبه خطا داشته و ناموفق بوده
                    break;

            }

            if (valid) // اگر محاسبه موفق بود
            {
                currentNumber = result; // نتیجه رو به عنوان عدد فعلی ذخیره کن
                txtDisplay.Text = result.ToString(); // نتیجه را در صفحه نمایش نشان بده
                storedNumber = 0; // عدد ذخیره شده را پاک کن
                currentOperator = ""; // عملگر را پاک کن
                isNewNumber = true; // آماده عدد جدید باش
                isPowerMode = false;
                // در واقع بعد از محاسبه موفق همه چیز ریست میشه تا کاربر عملیات جدید رو شروع کنه
            }
            updateStatusLabel(); // بروزرسانی لیبل وضعیت
        }



        






        // توابع علمی
        private void toggleSign() // این تابع نیازی به عدد دوم ندارد و تغییر علامت را انجام میدهد
        {
            if (isError) return; // بدیهی
            currentNumber = -currentNumber;
            txtDisplay.Text = currentNumber.ToString();
            updateStatusLabel();
        }

        private void square() // این تابع نیازی به عدد دوم ندارد و مجذور عدد را حساب میکند
        {
            if (isError) return; // بدیهی
            currentNumber = currentNumber * currentNumber;
            txtDisplay.Text = currentNumber.ToString();
            updateStatusLabel();
        }

        private void squareRoot() // این تابع نیازی به عدد دوم ندارد و جذر عدد را محاسبه میکند
        {
            if (isError) return; // بدیهی
            if (currentNumber < 0) // اگر زیر رادیکال عدد منفی بود
            {
                txtDisplay.Text = "خطا"; // خطا بده زیرا زیر رادیکال نمیتواند منفی باشد
                lblStatus.Text = "ریشه منفی";
                isError = true; // چراغ خطا رو روشن کن
                disableAllExceptNumbersAndClear();

                return;
            } // در غیر این صورت
            currentNumber = Math.Sqrt(currentNumber); // ریشه دوم را به کمک تابع اماده سی شارپ حساب کن
            txtDisplay.Text = currentNumber.ToString();
            updateStatusLabel();
        }

        private void absolute() // تابع ابسولوت یا قدرمطلق
        {
            if (isError) return; //بدیهی
            currentNumber = Math.Abs(currentNumber);
            txtDisplay.Text = currentNumber.ToString();
            updateStatusLabel();
        }

        private void factorial() // تابع فاکتوریل
        {
            if (isError) return;

            // بررسی عدد منفی : عدد منفی نمیتواند وارد تابع فاکتوریل بشود
            if (currentNumber < 0)
            {
                txtDisplay.Text = "خطا";
                lblStatus.Text = "تابع فاکتوریل اعداد منفی را قبول نمیکند";
                isError = true;
                disableAllExceptNumbersAndClear();
                return;
            }

            // بررسی اعشاری بودن : عدد اعشاری نمیتواند وارد تابع فاکتوریل بشود
            if (currentNumber != Math.Floor(currentNumber))
            {
                txtDisplay.Text = "خطا";
                lblStatus.Text = "تابع فاکتوریل اعداد اعشاری را قبول نمیکند";
                isError = true;
                disableAllExceptNumbersAndClear();
                return;
            }

            int n = (int)currentNumber; // تبدیل به عدد صحیح
            
            // بررسی عدد خیلی بزرگ
            if (n > 170)
            {
                txtDisplay.Text = "خطا";
                lblStatus.Text = "عدد خیلی بزرگ است";
                isError = true;
                disableAllExceptNumbersAndClear();
                return;
            }
            double result = factorialWithMemoization(n);
            currentNumber = result;
            txtDisplay.Text = currentNumber.ToString();
            updateStatusLabel();


        }

        private double factorialWithMemoization(int n)
        {

            // اگر قبلا محاسبه شده از ارایه بخون
            if (factorialCache[n] != 0) return factorialCache[n];


            // شرط پایه
            if (n <= 1)
            {
                factorialCache[n] = 1;
            }
            else
            {
                factorialCache[n] = n * factorialWithMemoization(n - 1); // محاسبه و ذخیره در آرایه
            }

            return factorialCache[n];

    


        }

        private void logarithm() // لگاریتم با پایه 10 : 10 به توان چند برسد تا بشود ایکس
        {
            if (isError) return;

            // بررسی عدد منفی یا صفر
            if (currentNumber <= 0)
            {
                txtDisplay.Text = "خطا";
                lblStatus.Text = "تابع لگاریتم برای اعداد منفی یا صفر تعریف نشده است";
                isError = true;
                disableAllExceptNumbersAndClear();
                return;
            }

            currentNumber = Math.Log10(currentNumber);
            txtDisplay.Text = currentNumber.ToString();
            updateStatusLabel();
        }

        private void naturalLogarithm() //  لگاریتم با پایه عدد نپر : عدد نپر به توان چند میشود ایکس؟
        {
            if (isError) return;

            // بررسی عدد منفی یا صفر
            if (currentNumber <= 0)
            {
                txtDisplay.Text = "خطا";
                lblStatus.Text = "تابع لگاریتم برای اعداد منفی یا صفر تعریف نمیشود";
                isError = true;
                disableAllExceptNumbersAndClear();
                return;
            }

            currentNumber = Math.Log(currentNumber);
            txtDisplay.Text = currentNumber.ToString();
            updateStatusLabel();
        }

        private void reciprocal() // معکوس
        {
            if (isError) return;

            if (currentNumber == 0)
            {
                txtDisplay.Text = "خطا";
                lblStatus.Text = "مخرج نمیتواند صفر باشد";
                isError = true;
                disableAllExceptNumbersAndClear();
                return;
            }

            currentNumber = 1 / currentNumber;
            txtDisplay.Text = currentNumber.ToString();
            updateStatusLabel();
        }

        private void setPower()
        {
            if (isError) return;

            // اگر قبلاً عملیاتی در جریان است، اول آن را محاسبه کن
            if (currentOperator != "" && !isNewNumber)
            {
                calculate();
            }

            // ذخیره پایه توان یا همان ایکس
            powerBase = currentNumber;
            isPowerMode = true;
            isNewNumber = true;

            // نمایش در لیبل وضعیت
            lblStatus.Text = powerBase.ToString() + " ^ ";
        }






        // توابع کمکی
        private void updateStatusLabel() // یک تابع بدون پارامتر میباشد و از متغیر های سراسری استفاده میکند و مسئول نمایش وضعیت در لیبل زیر نمایشگر است
        {
            if (isError) // اگر چراغ خطا روشن باشد
                return;
            else if (currentOperator != "") // اگر خطا نباشد و عملگر فعال باشد
                lblStatus.Text = storedNumber.ToString() + " " + currentOperator; // در لیبل عملیات رو همراه با ذکر عملگر بنویس
            else // اگر خطا نباشد و عملگر فعال نباشد
                lblStatus.Text = currentNumber.ToString(); // فقط عدد فعلی را در لیبل نمایش بده
        }

        private void clearAll() // یک تابع بدون پارامتر که همه چیز را از متغیر های سراسری میخواند و برای ریست کردن ماشین حساب استفاده میشود
        {
            // پاک کردن مقادیر عددی
            txtDisplay.Text = "0";
            lblStatus.Text = "";
            currentNumber = 0;
            storedNumber = 0;
            currentOperator = "";
            isNewNumber = true;
            isError = false;
            isPowerMode = false;
            powerBase = 0;

            // فعال کردن همه دکمه‌هایی که قبلاً غیرفعال شده بودند
            // دلیل؟
            // اگر قبلا خطایی رخ داده باشد مثل تقسیم بر صفر
            //disableAllExceptNumberAndClear تابع
            // میاد این دکمه های زیر رو غیرفعال میکنه حالا ما با زدن دکمه کلیر باید دوباره فعالشون کنیم
            // مفهوم اینیبل = ترو یا فالس یعنی اینکه دکمه فعال یا غیر فعال است
            btnPlus.Enabled = true;
            btnMinus.Enabled = true;
            btnMultiply.Enabled = true;
            btnDivide.Enabled = true;
            btnEqual.Enabled = true;
            btnSign.Enabled = true;
            btnSquare.Enabled = true;
            btnSqrt.Enabled = true;
            btnReciprocal.Enabled = true;
            btnPower.Enabled = true;
            btnMod.Enabled = true;
            btnLog.Enabled = true;
            btnLn.Enabled = true;
            btnFactorial.Enabled = true;
            btnAbs.Enabled = true;
            btnBackspace.Enabled = true;
            btnDot.Enabled = true;
            /*btn0.Enabled = true;
            btn1.Enabled = true;
            btn2.Enabled = true;
            btn3.Enabled = true;
            btn4.Enabled = true;
            btn5.Enabled = true;
            btn6.Enabled = true;
            btn7.Enabled = true;
            btn8.Enabled = true;
            btn9.Enabled = true;*/


        }

        private void backSpace()
        {
            if (isError) return;

            //اگر کاربر تازه عملگر زده یا توی صفحه 0 هست جایی برای حذف نداره
            if (isNewNumber || txtDisplay.Text == "0") return;

            // اگر روی صفحه تنها یک کاراکتر است یا کاراکتر اول است و منفی است پس از یک بک اسپیس باید صفحه نمایش صفر شود
            if (txtDisplay.Text.Length == 1 ||
                (txtDisplay.Text.Length == 2 && txtDisplay.Text.StartsWith("-")))
            {
                txtDisplay.Text = "0";
                isNewNumber = true;
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text.Remove(txtDisplay.Text.Length - 1); // کاراکتر اندیس ان منهای یک را حذف میکند که میشود همان اخرین خانه
            }

            currentNumber = double.Parse(txtDisplay.Text);
            updateStatusLabel();
        }

        private void disableAllExceptNumbersAndClear() // اگر کاربر خطا انجام دهد این تابع فرخوانی میشود و کل دکمه های غیر از اعداد و دکمه کلیر را غیرفعال میکند
        {
            btnPlus.Enabled = false;
            btnMinus.Enabled = false;
            btnMultiply.Enabled = false;
            btnDivide.Enabled = false;
            btnEqual.Enabled = false;
            btnSign.Enabled = false;
            btnSquare.Enabled = false;
            btnSqrt.Enabled = false;
            btnReciprocal.Enabled = false;
            btnPower.Enabled = false;
            btnMod.Enabled = false;
            btnLog.Enabled = false;
            btnLn.Enabled = false;
            btnFactorial.Enabled = false;
            btnAbs.Enabled = false;
            btnBackspace.Enabled = false;
            btnDot.Enabled = false;
            btnClear.Focus();
            /*btn0.Enabled = false;
            btn1.Enabled = false;
            btn2.Enabled = false;
            btn3.Enabled = false;
            btn4.Enabled = false;
            btn5.Enabled = false;
            btn6.Enabled = false;
            btn7.Enabled = false;
            btn8.Enabled = false;
            btn9.Enabled = false;*/
        }



















        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void txtDisplay_TextChanged(object sender, EventArgs e)
        {

        }

        
        

       
    }
}
